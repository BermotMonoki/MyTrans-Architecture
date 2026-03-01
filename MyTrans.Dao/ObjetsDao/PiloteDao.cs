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
    public class PiloteDao : BaseObjetDao<PiloteObjet>
    {
        private const string SP_AJOUTER_PERSONNE = "[MyTrans].[sp_ajouter_personne]";

        private const string SP_AJOUTER_PILOTE = "[MyTrans].[sp_ajouter_pilote]";

        private const string SP_MODIFIER_PERSONNE = "[MyTrans].[sp_modifier_personne]";

        private const string SP_MODIFIER_PILOTE = "[MyTrans].[sp_modifier_pilote]";

        private const string SP_SUPPRIMER_PERSONNE = "[MyTrans].[sp_supprimer_personne]";

        private const string SP_SUPPRIMER_PILOTE = "[MyTrans].[sp_supprimer_pilote]";

        // Le constructeur.

        public PiloteDao() { }

        public override void Ajouter(PiloteObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                // Création de la commande personne.

                SqlCommand commandePersonne = Connexion.CreerCommande(SP_AJOUTER_PERSONNE, CommandType.StoredProcedure);

                // Création de la transaction.

                SqlTransaction transaction = Connexion.Transaction;

                commandePersonne.Parameters.AddWithValue("@idPersonne", objet.Id);
                commandePersonne.Parameters.AddWithValue("@nom", objet.Nom);
                commandePersonne.Parameters.AddWithValue("@prenom", objet.Prenom);

                SqlCommand commandePilote = Connexion.CreerCommande(SP_AJOUTER_PILOTE, CommandType.StoredProcedure);

                commandePilote.Parameters.AddWithValue("@idPersonne", objet.Id);
                commandePilote.Parameters.AddWithValue("@permisTrain", objet.PermisTrain);
                commandePilote.Parameters.AddWithValue("@permisAvion", objet.PermisAvion);
                commandePilote.Parameters.AddWithValue("@dateEmbauche", objet.DateEmbauche);
                commandePilote.Parameters.AddWithValue("@photo",objet.Photo);
                
                // Ouverture de la connexion et démarrage de la transaction.

                Connexion.Ouvrir();
                Connexion.DemarrerTransaction();

                // Fixation des commandes à exécuter dans la transaction.

                commandePersonne.Transaction = transaction;
                commandePilote.Transaction = transaction;

                // Exécution des commandes.

                commandePersonne.ExecuteNonQuery();
                commandePilote.ExecuteNonQuery();

                // Validation de la transaction et fermeture de la connexion.

                Connexion.ValiderTransaction();
                Connexion.Fermer();
            }
        }

        public override void Modifier(PiloteObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                // Création de la commande personne.

                SqlCommand commandePersonne = Connexion.CreerCommande(SP_MODIFIER_PERSONNE, CommandType.StoredProcedure);

                // Création de la transaction.

                SqlTransaction transaction = Connexion.Transaction;

                commandePersonne.Parameters.AddWithValue("@idPersonne", objet.Id);
                commandePersonne.Parameters.AddWithValue("@nom", objet.Nom);
                commandePersonne.Parameters.AddWithValue("@prenom", objet.Prenom);

                SqlCommand commandePilote = Connexion.CreerCommande(SP_MODIFIER_PILOTE, CommandType.StoredProcedure);

                commandePilote.Parameters.AddWithValue("@idPersonne", objet.Id);
                commandePilote.Parameters.AddWithValue("@permisTrain", objet.PermisTrain);
                commandePilote.Parameters.AddWithValue("@permisAvion", objet.PermisAvion);
                commandePilote.Parameters.AddWithValue("@dateEmbauche", objet.DateEmbauche);
                commandePilote.Parameters.AddWithValue("@photo", objet.Photo);


                // Ouverture de la connexion et démarrage de la transaction.

                Connexion.Ouvrir();
                Connexion.DemarrerTransaction();

                // Fixation des commandes à exécuter dans la transaction.

                commandePersonne.Transaction = transaction;
                commandePilote.Transaction = transaction;

                // Exécution des commandes.

                commandePersonne.ExecuteNonQuery();
                commandePilote.ExecuteNonQuery();

                // Validation de la transaction et fermeture de la connexion.

                Connexion.ValiderTransaction();
                Connexion.Fermer();
            }
        }

        public override void Supprimer(PiloteObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                SqlCommand commandePersonne = Connexion.CreerCommande(SP_SUPPRIMER_PERSONNE, CommandType.StoredProcedure);

                // Création de la transaction.

                SqlTransaction transaction = Connexion.Transaction;

                // Création des commandes à exécuter dans la transaction.

                commandePersonne.Parameters.AddWithValue("@idPersonne", objet.Id);

                SqlCommand commandePilote = Connexion.CreerCommande(SP_SUPPRIMER_PILOTE, CommandType.StoredProcedure);

                commandePilote.Parameters.AddWithValue("@idPersonne", objet.Id);

                // Ouverture de la connexion et démarrage de la transaction.

                Connexion.Ouvrir();
                Connexion.DemarrerTransaction();

                // Fixation des commandes à exécuter dans la transaction.

                commandePersonne.Transaction = transaction;
                commandePilote.Transaction = transaction;

                // Exécution des commandes.

                commandePersonne.ExecuteNonQuery();
                commandePilote.ExecuteNonQuery();


                // Validation de la transaction et fermeture de la connexion.

                Connexion.ValiderTransaction();
                Connexion.Fermer();
            }
        }
    }
}
