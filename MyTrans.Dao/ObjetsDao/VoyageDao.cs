using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTrans.Dao.Objets;

namespace MyTrans.Dao.ObjetsDao
{
    public class VoyageDao : BaseObjetDao<VoyageObjet>
    {
        private string idVoyage;

        private DataTable tableVoyage = null;

        private const string FX_NOUVEAU_ID_VOYAGE = "SELECT [MyTrans].[fx_nouveau_id_voyage] ()";

        private const string SP_AJOUTER_VOYAGE = "[MyTrans].[sp_ajouter_voyage]";

        private const string SP_MODIFIER_VOYAGE = "[MyTrans].[sp_modifier_voyage]";

        private const string SP_SUPPRIMER_VOYAGE = "[MyTrans].[sp_supprimer_voyage]";

        private const string REQUETE_SELECT_CHAMPSDEGRID = "SELECT id_voyage as [ID Voyage], " +
                                                           "id_vehicule as [ID Véhicule], " +
                                                           "id_destination_depart as [ID Destination départ], " +
                                                           "id_destination_arrivee as [ID Destination arrivée], " +
                                                           "heure_depart as [Heure de départ], " +
                                                           "duree as [Durée]"  +
                                                           "FROM MyTrans.Voyage";

        private const string REQUETE_CHECKEDLISTBOX_LISTE_PASSAGER = @"SELECT rtrim(p.prenom) + ' ' + rtrim(p.nom) as [Passager]
                                                                   FROM MyTrans.Personne p
                                                                   JOIN MyTrans.Passager pa 
                                                                   ON pa.id_personne = p.id_personne";

        private const string REQUETE_CHECKEDLISTBOX_LISTE_PILOTE = @"SELECT rtrim(p.prenom) + ' ' + rtrim(p.nom) as [Pilote]
                                                                   FROM MyTrans.Personne p
                                                                   JOIN MyTrans.Pilote pi
                                                                   ON pi.id_personne = p.id_personne";

        private const string REQUETE_CBXVEHICULE = @"SELECT * FROM MyTrans.Vehicule";

        private const string REQUETE_CBX_DESTINATION_DEPART = @"SELECT d.libelle_destination
                                                            FROM MyTrans.Destination d
                                                            JOIN MyTrans.Destination_Depart dp
                                                            ON dp.id_destination = d.id_destination";

        private const string REQUETE_CBX_DESTINATION_ARRIVEE = @"SELECT d.libelle_destination
                                                            FROM MyTrans.Destination d
                                                            JOIN MyTrans.Destination_Arrivee da
                                                            ON da.id_destination = d.id_destination";

        // Le constructeur.

        public VoyageDao() { }

        public new string Nouveau()
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                Connexion.Ouvrir();
                SqlCommand commande = Connexion.CreerCommande(FX_NOUVEAU_ID_VOYAGE);
                this.idVoyage = commande.ExecuteScalar().ToString();
                Connexion.Fermer();
            }
            return this.idVoyage;
        }

        public override void Ajouter(VoyageObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                // Création de la commande personne.

                SqlCommand commandeVoyage = Connexion.CreerCommande(SP_AJOUTER_VOYAGE, CommandType.StoredProcedure);

                commandeVoyage.Parameters.AddWithValue("@idVoyage", objet.Id);
                commandeVoyage.Parameters.AddWithValue("@idVehicule", objet.IdVehicule);
                commandeVoyage.Parameters.AddWithValue("@idPassager", objet.IdPassager);
                commandeVoyage.Parameters.AddWithValue("@idPilote", objet.IdPilote);
                commandeVoyage.Parameters.AddWithValue("@idDestinationDepart", objet.IdDestinationDepart);
                commandeVoyage.Parameters.AddWithValue("@idDestinationArrivee", objet.IdDestinationArrivee);
                commandeVoyage.Parameters.AddWithValue("@heureDepart", objet.HeureDepart);
                commandeVoyage.Parameters.AddWithValue("@duree", objet.Duree);

                // Ouverture de la connexion.

                Connexion.Ouvrir();

                // Exécution de la commande.

                commandeVoyage.ExecuteNonQuery();

                // fermeture de la connexion.

                Connexion.Fermer();
            }
        }

        public override void Modifier(VoyageObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                // Création de la commande personne.

                SqlCommand commandeVoyage = Connexion.CreerCommande(SP_MODIFIER_VOYAGE, CommandType.StoredProcedure);

                commandeVoyage.Parameters.AddWithValue("@idVoyage", objet.Id);
                commandeVoyage.Parameters.AddWithValue("@idVehicule", objet.IdVehicule);
                commandeVoyage.Parameters.AddWithValue("@idPassager", objet.IdPassager);
                commandeVoyage.Parameters.AddWithValue("@idPilote", objet.IdPilote);
                commandeVoyage.Parameters.AddWithValue("@idDestinationDepart", objet.IdDestinationDepart);
                commandeVoyage.Parameters.AddWithValue("@idDestinationArrivee", objet.IdDestinationArrivee);
                commandeVoyage.Parameters.AddWithValue("@heureDepart", objet.HeureDepart);
                commandeVoyage.Parameters.AddWithValue("@duree", objet.Duree);

                // Ouverture de la connexion.

                Connexion.Ouvrir();

                // Exécution de la commande.

                commandeVoyage.ExecuteNonQuery();

                // fermeture de la connexion.

                Connexion.Fermer();
            }
        }

        public override void Supprimer(VoyageObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                // Création de la commande personne.

                SqlCommand commandeVoyage = Connexion.CreerCommande(SP_SUPPRIMER_VOYAGE, CommandType.StoredProcedure);

                commandeVoyage.Parameters.AddWithValue("@idVoyage", objet.Id);
                
                // Ouverture de la connexion.

                Connexion.Ouvrir();

                // Exécution de la commande.

                commandeVoyage.ExecuteNonQuery();

                // fermeture de la connexion.

                Connexion.Fermer(); 
            }
        }
        public override DataTable ChampsDeGrid()
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                Connexion.Ouvrir();
                SqlCommand commande = Connexion.CreerCommande(REQUETE_SELECT_CHAMPSDEGRID);
                SqlDataAdapter da = new SqlDataAdapter();
                this.tableVoyage = new DataTable();
                commande.Connection = connexion;
                da.SelectCommand = commande;
                da.Fill(tableVoyage);
                Connexion.Fermer();
            }
            return this.tableVoyage;
        }

        public DataSet CheckedListBoxListePassagerFill()
        {
            Connexion = new Connexion();

            using(SqlConnection connexion = Connexion.ConnexionBdd)
            {
                Connexion.Ouvrir();
                SqlDataAdapter sqlDtAdapt = new SqlDataAdapter(REQUETE_CHECKEDLISTBOX_LISTE_PASSAGER, connexion);
                sqlDtAdapt.SelectCommand.CommandType = CommandType.Text;
                DataSet ds = new DataSet();
                sqlDtAdapt.Fill(ds, "MyTrans.Personne");
                Connexion.Fermer();
                return ds;
            }
        }

        public DataSet checkedListBoxListePiloteFill()
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                Connexion.Ouvrir();
                SqlDataAdapter sqlDtAdapt = new SqlDataAdapter(REQUETE_CHECKEDLISTBOX_LISTE_PILOTE, connexion);
                sqlDtAdapt.SelectCommand.CommandType = CommandType.Text;
                DataSet ds = new DataSet();
                sqlDtAdapt.Fill(ds, "MyTrans.Personne");
                Connexion.Fermer();
                return ds;
            }
        }

        public DataSet CbxVehiculeFill()
        {
            Connexion = new Connexion();

            using(SqlConnection connexion = Connexion.ConnexionBdd)
            {
                Connexion.Ouvrir();
                SqlDataAdapter sqlDtAdapt = new SqlDataAdapter(REQUETE_CBXVEHICULE, connexion);
                sqlDtAdapt.SelectCommand.CommandType = CommandType.Text;
                DataSet ds = new DataSet();
                sqlDtAdapt.Fill(ds, "MyTrans.Vehicule");
                Connexion.Fermer();
                return ds;
            }
        }

        public DataSet CbxDestinationDepartFill()
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                Connexion.Ouvrir();
                SqlDataAdapter sqlDtAdapt = new SqlDataAdapter(REQUETE_CBX_DESTINATION_DEPART, connexion);
                sqlDtAdapt.SelectCommand.CommandType = CommandType.Text;
                DataSet ds = new DataSet();
                sqlDtAdapt.Fill(ds, "MyTrans.Destination");
                Connexion.Fermer();
                return ds;
            }
        }

        public DataSet CbxDestinationArriveeFill()
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                Connexion.Ouvrir();
                SqlDataAdapter sqlDtAdapt = new SqlDataAdapter(REQUETE_CBX_DESTINATION_ARRIVEE, connexion);
                sqlDtAdapt.SelectCommand.CommandType = CommandType.Text;
                DataSet ds = new DataSet();
                sqlDtAdapt.Fill(ds, "MyTrans.Destination");
                Connexion.Fermer();
                return ds;
            }
        }

        // Méthode permettant de récupérer idPassager.

        public string GetIdPassager(string prenom, string nom)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                Connexion.Ouvrir();
                string idPassager = string.Empty;
                SqlCommand cmd = new SqlCommand("SELECT pa.id_personne " +
                                                "FROM MyTrans.Passager pa " +
                                                "JOIN MyTrans.Personne p " +
                                                "ON p.id_personne = pa.id_personne " +
                                                "WHERE prenom = '" + prenom + "' AND nom LIKE '" + nom + "%'",connexion);
                SqlDataReader reader;
                reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        idPassager = reader.GetValue(0).ToString();
                    }
                }

                reader.Close();

                return idPassager;
            }
        }

        // Méthode permettant de récupérer idPilote.

        public string GetIdPilote(string prenom, string nom)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                Connexion.Ouvrir();
                string idPilote = string.Empty;
                SqlCommand cmd = new SqlCommand("SELECT pi.id_personne " +
                                                "FROM MyTrans.Pilote pi " +
                                                "JOIN MyTrans.Personne p " +
                                                "ON p.id_personne = pi.id_personne " +
                                                "WHERE prenom = '" + prenom + "' AND nom LIKE '" + nom + "%'",connexion);
                SqlDataReader reader;
                reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        idPilote = reader.GetValue(0).ToString();
                    }
                }

                reader.Close();

                return idPilote;
            }
        }

        public string GetIdDestinationDepart(string libelleDestination)
        {
            Connexion = new Connexion();

            using(SqlConnection connexion = Connexion.ConnexionBdd)
            {
                Connexion.Ouvrir();
                string idDestinationDepart = string.Empty;
                SqlCommand cmd = new SqlCommand("SELECT dp.id_destination " +
                                                "FROM MyTrans.Destination_Depart dp " +
                                                "JOIN MyTrans.Destination d " +
                                                "ON d.id_destination = dp.id_destination " +
                                                "WHERE d.libelle_destination = '" + libelleDestination + "'",connexion);
                SqlDataReader reader;
                reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        idDestinationDepart = reader.GetValue(0).ToString();
                    }
                }

                reader.Close();

                return idDestinationDepart;
            }
        }

        public string GetIdDestinationArrivee(string libelleDestination)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                Connexion.Ouvrir();
                string idDestinationArrivee = string.Empty;
                SqlCommand cmd = new SqlCommand("SELECT da.id_destination " +
                                                "FROM MyTrans.Destination_Arrivee da " + 
                                                "JOIN MyTrans.Destination d " +
                                                "ON d.id_destination = da.id_destination " +
                                                "WHERE d.libelle_destination = '" + libelleDestination + "'", connexion);
                SqlDataReader reader;
                reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        idDestinationArrivee = reader.GetValue(0).ToString();
                    }
                }

                reader.Close();

                return idDestinationArrivee;
            }
        }
    }
}
