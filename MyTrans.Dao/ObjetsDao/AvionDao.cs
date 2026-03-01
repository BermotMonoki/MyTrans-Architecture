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
    public class AvionDao : BaseObjetDao<AvionObjet>
    {
        private const string SP_AJOUTER_VEHICULE = "[MyTrans].[sp_ajouter_vehicule]";

        private const string SP_AJOUTER_AVION = "[MyTrans].[sp_ajouter_avion]";

        private const string SP_MODIFIER_VEHICULE = "[MyTrans].[sp_modifier_vehicule]";

        private const string SP_MODIFIER_AVION = "[MyTrans].[sp_modifier_avion]";

        private const string SP_SUPPRIMER_VEHICULE = "[MyTrans].[sp_supprimer_vehicule]";

        private const string SP_SUPPRIMER_AVION = "[MyTrans].[sp_supprimer_avion]";

        // Le constructeur.

        public AvionDao()
        {

        }

        public override void Ajouter(AvionObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                // Création de la commande véhicule.

                SqlCommand commandeVehicule = Connexion.CreerCommande(SP_AJOUTER_VEHICULE, CommandType.StoredProcedure);

                // Création de la transaction.

                SqlTransaction transaction = Connexion.Transaction;

                // Passage de paramètres.

                commandeVehicule.Parameters.AddWithValue("@idVehicule", objet.Id);
                commandeVehicule.Parameters.AddWithValue("@poids", objet.Poids);
                commandeVehicule.Parameters.AddWithValue("@nombrePassagers", objet.NombrePassagers);

                // Création de la commande avion.

                SqlCommand commandeAvion = Connexion.CreerCommande(SP_AJOUTER_AVION, CommandType.StoredProcedure);

                commandeAvion.Parameters.AddWithValue("@idVehicule", objet.Id);
                commandeAvion.Parameters.AddWithValue("@capaciteReservoir", objet.CapaciteReservoir);

                // Ouverture de la connexion et démarrage de la transaction.

                Connexion.Ouvrir();
                Connexion.DemarrerTransaction();

                // Fixation des commandes à exécuter dans la transaction.

                commandeVehicule.Transaction = transaction;
                commandeAvion.Transaction = transaction;

                // Exécution des commandes.

                commandeVehicule.ExecuteNonQuery();
                commandeAvion.ExecuteNonQuery();

                // Validation de la transaction et fermeture de la connexion.

                Connexion.ValiderTransaction();
                Connexion.Fermer();
            }
        }

        public override void Modifier(AvionObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                // Création de la commande véhicule.

                SqlCommand commandeVehicule = Connexion.CreerCommande(SP_MODIFIER_VEHICULE, CommandType.StoredProcedure);

                // Création de la transaction.

                SqlTransaction transaction = Connexion.Transaction;

                // Passage de paramètres.

                commandeVehicule.Parameters.AddWithValue("@idVehicule", objet.Id);
                commandeVehicule.Parameters.AddWithValue("@poids", objet.Poids);
                commandeVehicule.Parameters.AddWithValue("@nombrePassagers", objet.NombrePassagers);

                // Création de la commande Avion.

                SqlCommand commandeAvion = Connexion.CreerCommande(SP_MODIFIER_AVION, CommandType.StoredProcedure);

                commandeAvion.Parameters.AddWithValue("@idVehicule", objet.Id);
                commandeAvion.Parameters.AddWithValue("@capaciteReservoir", objet.CapaciteReservoir);

                // Ouverture de la connexion et démarrage de la transaction.

                Connexion.Ouvrir();
                Connexion.DemarrerTransaction();

                // Fixation des commandes à exécuter dans la transaction.

                commandeVehicule.Transaction = transaction;
                commandeAvion.Transaction = transaction;

                // Exécution des commandes.

                commandeVehicule.ExecuteNonQuery();
                commandeAvion.ExecuteNonQuery();

                // Validation de la transaction et fermeture de la connexion.

                Connexion.ValiderTransaction();
                Connexion.Fermer();
            }
        }

        public override void Supprimer(AvionObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                // Création de la commande véhicule.

                SqlCommand commandeVehicule = Connexion.CreerCommande(SP_SUPPRIMER_VEHICULE, CommandType.StoredProcedure);

                // Création de la transaction.

                SqlTransaction transaction = Connexion.Transaction;

                // Passage de paramètres.

                commandeVehicule.Parameters.AddWithValue("@idVehicule", objet.Id);

                // Création de la commande avion.

                SqlCommand commandeTrain = Connexion.CreerCommande(SP_SUPPRIMER_AVION, CommandType.StoredProcedure);

                // Passage de paramètres.

                commandeTrain.Parameters.AddWithValue("@idVehicule", objet.Id);

                // Ouverture de la connexion et Démarrage de la transaction.

                Connexion.Ouvrir();
                Connexion.DemarrerTransaction();

                // Fixation des commandes à exécuter dans la transaction.

                commandeVehicule.Transaction = transaction;
                commandeTrain.Transaction = transaction;

                // Exécution des commandes.

                commandeVehicule.ExecuteNonQuery();
                commandeTrain.ExecuteNonQuery();

                // Validation de la transaction et fermeture de la connexion.

                Connexion.ValiderTransaction();
                Connexion.Fermer();
            }
        }
    }
}
