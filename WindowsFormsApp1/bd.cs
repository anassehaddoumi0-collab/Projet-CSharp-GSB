using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace WindowsFormsApp1
{
    public class BD
    {
         MySqlConnection conn;

        public void Load()
        {
            string connStr =
            "Server=127.0.0.1;Database=gestionmateriel;Uid=root;Password=;";

            conn =
            new MySqlConnection(connStr);
        }
        public string ConnexionEmploye(
 string mail,
 string motDePasse)
        {
            conn.Open();

            MySqlCommand cmd =
            conn.CreateCommand();

            cmd.CommandText =
            "SELECT type FROM employe " +
            "WHERE mail=@mail " +
            "AND motDePasse=@motDePasse";

            cmd.Parameters.AddWithValue(
            "@mail",
            mail);

            cmd.Parameters.AddWithValue(
            "@motDePasse",
            motDePasse);

            object resultat =
            cmd.ExecuteScalar();

            conn.Close();

            if (resultat == null)
            {
                return "";
            }

            return resultat.ToString();
        }
        public void AjouterEmploye(
        Employe e)
        {
            conn.Open();

            MySqlCommand cmd =
            conn.CreateCommand();

            cmd.CommandText =
            "INSERT INTO employe " +
            "(type, nom, prenom, mail) " +
            "VALUES " +
            "(@type, @nom, @prenom, @mail)";

            cmd.Parameters.AddWithValue(
                "@type",
                e.Type);

            cmd.Parameters.AddWithValue(
                "@nom",
                e.Nom);

            cmd.Parameters.AddWithValue(
                "@prenom",
                e.Prenom);

            cmd.Parameters.AddWithValue(
                "@mail",
                e.Mail);

            cmd.ExecuteNonQuery();

            conn.Close();
        }
        public List<string> VoirEmployes()
        {
            List<string> liste =
            new List<string>();

            conn.Open();

            MySqlCommand cmd =
            conn.CreateCommand();

            cmd.CommandText =
            "SELECT nom, prenom, mail " +
            "FROM employe";

            MySqlDataReader reader =
            cmd.ExecuteReader();

            while (reader.Read())
            {
                liste.Add(
                reader["nom"] + " | " +
                reader["prenom"] + " | " +
                reader["mail"]);
            }

            conn.Close();

            return liste;
        }
        public void ModifierEmploye(
            Employe e)
        {
            conn.Open();

            MySqlCommand cmd =
            conn.CreateCommand();

            cmd.CommandText =
            "UPDATE employe " +
            "SET type=@type, " +
            "nom=@nom, " +
            "prenom=@prenom, " +
            "mail=@mail " +
            "WHERE idEmploye=@id";

            cmd.Parameters.AddWithValue(
                "@id",
                e.IdEmploye);

            cmd.Parameters.AddWithValue(
                "@type",
                e.Type);

            cmd.Parameters.AddWithValue(
                "@nom",
                e.Nom);

            cmd.Parameters.AddWithValue(
                "@prenom",
                e.Prenom);

            cmd.Parameters.AddWithValue(
                "@mail",
                e.Mail);

            cmd.ExecuteNonQuery();

            conn.Close();
        }
        public void SupprimerEmploye(
            int idEmploye)
        {
            conn.Open();

            MySqlCommand cmd =
            conn.CreateCommand();

            cmd.CommandText =
            "DELETE FROM employe " +
            "WHERE idEmploye=@id";

            cmd.Parameters.AddWithValue(
                "@id",
                idEmploye);

            cmd.ExecuteNonQuery();

            conn.Close();
        }
        public void AjouterMateriel(
            Materiel m)
        {
            conn.Open();

            MySqlCommand cmd =
            conn.CreateCommand();

            cmd.CommandText =
            "INSERT INTO materiel " +
            "(nomMat, type, dateAchat, description) " +
            "VALUES " +
            "(@nomMat, @type, @dateAchat, @description)";

            cmd.Parameters.AddWithValue(
                "@nomMat",
                m.NomMat);

            cmd.Parameters.AddWithValue(
                "@type",
                m.Type);

            cmd.Parameters.AddWithValue(
                "@dateAchat",
                m.DateAchat);

            cmd.Parameters.AddWithValue(
                "@description",
                m.Description);

            cmd.ExecuteNonQuery();

            conn.Close();
        }
        public void SupprimerMateriel(
            int idMateriel)
        {
            conn.Open();

            MySqlCommand cmd =
            conn.CreateCommand();

            cmd.CommandText =
            "DELETE FROM materiel " +
            "WHERE idMateriel=@id";

            cmd.Parameters.AddWithValue(
                "@id",
                idMateriel);

            cmd.ExecuteNonQuery();

            conn.Close();
        }
        public List<string> VoirMateriels()
        {
            List<string> liste = new List<string>();

            conn.Open();

            MySqlCommand cmd = conn.CreateCommand();

            cmd.CommandText =
            "SELECT nomMat, type, dateAchat, description FROM materiel";

            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                string ligne =
                    reader["nomMat"].ToString() + " | " +
                    reader["type"].ToString() + " | " +
                    reader["dateAchat"].ToString() + " | " +
                    reader["description"].ToString();

                liste.Add(ligne);
            }

            conn.Close();

            return liste;
        }
        public void AjouterIncident(
            Incident i)
        {
            conn.Open();

            MySqlCommand cmd =
            conn.CreateCommand();

            cmd.CommandText =
            "INSERT INTO incident " +
            "(type, dateIncident, description, etat) " +
            "VALUES " +
            "(@type, @dateIncident, @description, @etat)";

            cmd.Parameters.AddWithValue(
                "@type",
                i.Type);

            cmd.Parameters.AddWithValue(
                "@dateIncident",
                i.Date);

            cmd.Parameters.AddWithValue(
                "@description",
                i.Description);

            cmd.Parameters.AddWithValue(
                "@etat",
                i.Etat);

            cmd.ExecuteNonQuery();

            conn.Close();
        }
        public void PrendreIncident(
            int idIncident)
        {
            conn.Open();

            MySqlCommand cmd =
            conn.CreateCommand();

            cmd.CommandText =
            "UPDATE incident " +
            "SET etat='en charge' " +
            "WHERE idIncident=@id";

            cmd.Parameters.AddWithValue(
                "@id",
                idIncident);

            cmd.ExecuteNonQuery();

            conn.Close();
        }
        public void ResoudreIncident(
            int idIncident)
        {
            conn.Open();

            MySqlCommand cmd =
            conn.CreateCommand();

            cmd.CommandText =
            "UPDATE incident " +
            "SET etat='résolu' " +
            "WHERE idIncident=@id";

            cmd.Parameters.AddWithValue(
                "@id",
                idIncident);

            cmd.ExecuteNonQuery();

            conn.Close();
        }
        public List<string> VoirIncidents()
        {
            List<string> liste = new List<string>();

            conn.Open();

            MySqlCommand cmd = conn.CreateCommand();

            cmd.CommandText =
            "SELECT idIncident, type, dateIncident, description, etat FROM incident";

            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                string ligne =
                    reader["idIncident"].ToString() + " | " +
                    reader["type"].ToString() + " | " +
                    reader["dateIncident"].ToString() + " | " +
                    reader["description"].ToString() + " | " +
                    reader["etat"].ToString();

                liste.Add(ligne);
            }

            conn.Close();

            return liste;
        }
        public void StatsIncidents()
        {
            conn.Open();

            MySqlCommand cmd =
            conn.CreateCommand();

            cmd.CommandText =
            "SELECT COUNT(*) FROM incident";

            cmd.ExecuteScalar();

            conn.Close();
        }
        public void StatsIncidentsResolus()
        {
            conn.Open();

            MySqlCommand cmd =
            conn.CreateCommand();

            cmd.CommandText =
            "SELECT COUNT(*) FROM incident " +
            "WHERE etat='résolu'";

            cmd.ExecuteScalar();

            conn.Close();
        }
        public void StatsTechniciens()
        {
            conn.Open();

            MySqlCommand cmd =
            conn.CreateCommand();

            cmd.CommandText =
            "SELECT COUNT(*) " +
            "FROM employe " +
            "WHERE type='technicien'";

            cmd.ExecuteScalar();

            conn.Close();
        }
        public void StatsUtilisateurs()
        {
            conn.Open();

            MySqlCommand cmd =
            conn.CreateCommand();

            cmd.CommandText =
            "SELECT COUNT(*) " +
            "FROM employe " +
            "WHERE type='utilisateur'";

            cmd.ExecuteScalar();

            conn.Close();
        }



    }
}
