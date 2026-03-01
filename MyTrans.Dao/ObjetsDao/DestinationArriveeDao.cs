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
    public class DestinationArriveeDao : BaseObjetDao<DestinationArriveeObjet>
    {
        private const string SP_AJOUTER_DESTINATION = "[MyTrans].[sp_ajouter_destination]";

        private const string SP_AJOUTER_DESTINATION_ARRIVEE = "[MyTrans].[sp_ajouter_destination_arrivee]";

        private const string SP_MODIFIER_DESTINATION = "[MyTrans].[sp_modifier_destination]";

        private const string SP_MODIFIER_DESTINATION_ARRIVEE = "[MyTrans].[sp_modifier_destination_arrivee]";

        private const string SP_SUPPRIMER_DESTINATION = "[MyTrans].[sp_supprimer_destination]";

        private const string SP_SUPPRIMER_DESTINATION_ARRIVEE = "[MyTrans].[sp_supprimer_destination_arrivee]";

        // Le constructeur.

        public DestinationArriveeDao()
        {

        }

        public override void Ajouter(DestinationArriveeObjet objet)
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

                SqlCommand commandeDestinationArrivee = Connexion.CreerCommande(SP_AJOUTER_DESTINATION_ARRIVEE, CommandType.StoredProcedure);

                commandeDestinationArrivee.Parameters.AddWithValue("@idDestination", objet.Id);

                // Ouverture de la connexion et démarrage de la transaction.

                Connexion.Ouvrir();
                Connexion.DemarrerTransaction();

                // Fixation des commandes à exécuter dans la transaction.

                commandeDestination.Transaction = transaction;
                commandeDestinationArrivee.Transaction = transaction;

                // Exécution des commandes.

                commandeDestination.ExecuteNonQuery();
                commandeDestinationArrivee.ExecuteNonQuery();

                // Validation de la transaction et fermeture de la connexion.

                Connexion.ValiderTransaction();
                Connexion.Fermer();
            }
        }

        public override void Modifier(DestinationArriveeObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                SqlCommand commandeDestination = Connexion.CreerCommande(SP_MODIFIER_DESTINATION, CommandType.StoredProcedure);

                // Création de la transaction.

                SqlTransaction transaction = Connexion.Transaction;

                commandeDestination.Parameters.AddWithValue("@idDestination", objet.Id);
                commandeDestination.Parameters.AddWithValue("@libelleDestination", objet.LibelleDestination);

                SqlCommand commandeDestinationArrivee = Connexion.CreerCommande(SP_MODIFIER_DESTINATION_ARRIVEE, CommandType.StoredProcedure);

                commandeDestinationArrivee.Parameters.AddWithValue("@idDestination", objet.Id);

                // Ouverture de la connexion et démarrage de la transaction.

                Connexion.Ouvrir();
                Connexion.DemarrerTransaction();

                // Fixation des commandes à exécuter dans la transaction.

                commandeDestination.Transaction = transaction;
                commandeDestinationArrivee.Transaction = transaction;

                // Exécution des commandes.

                commandeDestination.ExecuteNonQuery();
                commandeDestinationArrivee.ExecuteNonQuery();


                // Validation de la transaction et fermeture de la connexion.

                Connexion.ValiderTransaction();
                Connexion.Fermer();
            }
        }

        public override void Supprimer(DestinationArriveeObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                SqlCommand commandeDestination = Connexion.CreerCommande(SP_SUPPRIMER_DESTINATION, CommandType.StoredProcedure);

                // Création de la transaction.

                SqlTransaction transaction = Connexion.Transaction;

                // Création des commandes à exécuter dans la transaction.

                commandeDestination.Parameters.AddWithValue("@idDestination", objet.Id);

                SqlCommand commandeDestinationArrivee = Connexion.CreerCommande(SP_SUPPRIMER_DESTINATION_ARRIVEE, CommandType.StoredProcedure);

                commandeDestinationArrivee.Parameters.AddWithValue("@idDestination", objet.Id);

                // Ouverture de la connexion et démarrage de la transaction.

                Connexion.Ouvrir();
                Connexion.DemarrerTransaction();

                // Fixation des commandes à exécuter dans la transaction.

                commandeDestination.Transaction = transaction;
                commandeDestinationArrivee.Transaction = transaction;

                // Exécution des commandes.

                commandeDestination.ExecuteNonQuery();
                commandeDestinationArrivee.ExecuteNonQuery();


                // Validation de la transaction et fermeture de la connexion.

                Connexion.ValiderTransaction();
                Connexion.Fermer();
            }
        }
    }
}
