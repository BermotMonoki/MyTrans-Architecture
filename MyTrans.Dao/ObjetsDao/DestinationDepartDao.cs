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
    public class DestinationDepartDao : BaseObjetDao<DestinationDepartObjet>
    {
        private string idDestination;

        private DataTable tableDestination = null;

        private const string REQUETE_SELECT_CHAMPSDEGRID = @"SELECT d.id_destination AS 'Id destination',
                                                           d.libelle_destination AS 'Libellé'
                                                           FROM MyTrans.Destination d 
                                                           LEFT OUTER JOIN MyTrans.Destination_Depart dp ON dp.id_destination = d.id_destination
                                                           LEFT OUTER JOIN MyTrans.Destination_Arrivee da ON da.id_destination = d.id_destination";

        private const string FX_NOUVEAU_ID_DESTINATION = "SELECT [MyTrans].[fx_nouveau_id_destination] ()";

        private const string SP_AJOUTER_DESTINATION = "[MyTrans].[sp_ajouter_destination]";

        private const string SP_AJOUTER_DESTINATION_DEPART = "[MyTrans].[sp_ajouter_destination_depart]";

        private const string SP_MODIFIER_DESTINATION = "[MyTrans].[sp_modifier_destination]";

        private const string SP_MODIFIER_DESTINATION_DEPART = "[MyTrans].[sp_modifier_destination_depart]";

        private const string SP_SUPPRIMER_DESTINATION = "[MyTrans].[sp_supprimer_destination]";

        private const string SP_SUPPRIMER_DESTINATION_DEPART = "[MyTrans].[sp_supprimer_destination_depart]";

        // Le constructeur.

        public DestinationDepartDao()
        {

        }

        public new string Nouveau()
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                Connexion.Ouvrir();
                SqlCommand commande = Connexion.CreerCommande(FX_NOUVEAU_ID_DESTINATION);
                this.idDestination = commande.ExecuteScalar().ToString();
                Connexion.Fermer();
            }
            return this.idDestination;
        }

        public override void Ajouter(DestinationDepartObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                // Création de la commande personne.

                SqlCommand commandeDestination = Connexion.CreerCommande(SP_AJOUTER_DESTINATION, CommandType.StoredProcedure);

                // Création de la transaction.

                SqlTransaction transaction = Connexion.Transaction;

                commandeDestination.Parameters.AddWithValue("@idDestination", objet.Id);
                commandeDestination.Parameters.AddWithValue("@libelleDestination", objet.LibelleDestination);

                SqlCommand commandeDestinationDepart = Connexion.CreerCommande(SP_AJOUTER_DESTINATION_DEPART, CommandType.StoredProcedure);

                commandeDestinationDepart.Parameters.AddWithValue("@idDestination", objet.Id);

                // Ouverture de la connexion et démarrage de la transaction.

                Connexion.Ouvrir();
                Connexion.DemarrerTransaction();

                // Fixation des commandes à exécuter dans la transaction.

                commandeDestination.Transaction = transaction;
                commandeDestinationDepart.Transaction = transaction;

                // Exécution des commandes.

                commandeDestination.ExecuteNonQuery();
                commandeDestinationDepart.ExecuteNonQuery();

                // Validation de la transaction et fermeture de la connexion.

                Connexion.ValiderTransaction();
                Connexion.Fermer();
            }
        }

        public override void Modifier(DestinationDepartObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                SqlCommand commandeDestination = Connexion.CreerCommande(SP_MODIFIER_DESTINATION, CommandType.StoredProcedure);

                // Création de la transaction.

                SqlTransaction transaction = Connexion.Transaction;

                commandeDestination.Parameters.AddWithValue("@idDestination", objet.Id);
                commandeDestination.Parameters.AddWithValue("@libelleDestination", objet.LibelleDestination);

                SqlCommand commandeDestinationDepart = Connexion.CreerCommande(SP_MODIFIER_DESTINATION_DEPART, CommandType.StoredProcedure);

                commandeDestinationDepart.Parameters.AddWithValue("@idDestination", objet.Id);

                // Ouverture de la connexion et démarrage de la transaction.

                Connexion.Ouvrir();
                Connexion.DemarrerTransaction();

                // Fixation des commandes à exécuter dans la transaction.

                commandeDestination.Transaction = transaction;
                commandeDestinationDepart.Transaction = transaction;

                // Exécution des commandes.

                commandeDestination.ExecuteNonQuery();
                commandeDestinationDepart.ExecuteNonQuery();


                // Validation de la transaction et fermeture de la connexion.

                Connexion.ValiderTransaction();
                Connexion.Fermer();
            }
        }

        public override void Supprimer(DestinationDepartObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                SqlCommand commandeDestination = Connexion.CreerCommande(SP_SUPPRIMER_DESTINATION, CommandType.StoredProcedure);

                // Création de la transaction.

                SqlTransaction transaction = Connexion.Transaction;

                // Création des commandes à exécuter dans la transaction.

                commandeDestination.Parameters.AddWithValue("@idDestination", objet.Id);

                SqlCommand commandeDestinationDepart = Connexion.CreerCommande(SP_SUPPRIMER_DESTINATION_DEPART, CommandType.StoredProcedure);

                commandeDestinationDepart.Parameters.AddWithValue("@idDestination", objet.Id);

                // Ouverture de la connexion et démarrage de la transaction.

                Connexion.Ouvrir();
                Connexion.DemarrerTransaction();

                // Fixation des commandes à exécuter dans la transaction.

                commandeDestination.Transaction = transaction;
                commandeDestinationDepart.Transaction = transaction;

                // Exécution des commandes.

                commandeDestination.ExecuteNonQuery();
                commandeDestinationDepart.ExecuteNonQuery();


                // Validation de la transaction et fermeture de la connexion.

                Connexion.ValiderTransaction();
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
                this.tableDestination = new DataTable();
                commande.Connection = connexion;
                da.SelectCommand = commande;
                da.Fill(tableDestination);
                Connexion.Fermer();
            }
            return this.tableDestination;
        }
    }
}
