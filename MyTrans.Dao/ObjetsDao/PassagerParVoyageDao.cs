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
    public class PassagerParVoyageDao : BaseObjetDao<PassagerParVoyageObjet>
    {
        private const string SP_AJOUTER_PASSAGER_PAR_VOYAGE = "[MyTrans].[sp_ajouter_passager_par_voyage]";

        private const string SP_MODIFIER_PASSAGER_PAR_VOYAGE = "[MyTrans].[sp_modifier_passager_par_voyage]";

        private const string SP_SUPPRIMER_PASSAGER_PAR_VOYAGE = "[MyTrans].[sp_supprimer_passager_par_voyage]";

        public PassagerParVoyageDao()
        {

        }
        public override void Ajouter(PassagerParVoyageObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                // Création de la commande personne.

                SqlCommand commandeVoyage = Connexion.CreerCommande(SP_AJOUTER_PASSAGER_PAR_VOYAGE, CommandType.StoredProcedure);

                commandeVoyage.Parameters.AddWithValue("@idPersonne", objet.IdPersonne);
                commandeVoyage.Parameters.AddWithValue("@idVoyage", objet.IdVoyage);
                
                // Ouverture de la connexion.

                Connexion.Ouvrir();

                // Exécution de la commande.

                commandeVoyage.ExecuteNonQuery();

                // fermeture de la connexion.

                Connexion.Fermer();
            }
        }

        public override void Modifier(PassagerParVoyageObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                // Création de la commande personne.

                SqlCommand commandeVoyage = Connexion.CreerCommande(SP_MODIFIER_PASSAGER_PAR_VOYAGE, CommandType.StoredProcedure);

                commandeVoyage.Parameters.AddWithValue("@idPersonne", objet.IdPersonne);
                commandeVoyage.Parameters.AddWithValue("@idVoyage", objet.IdVoyage);

                // Ouverture de la connexion.

                Connexion.Ouvrir();

                // Exécution de la commande.

                commandeVoyage.ExecuteNonQuery();

                // fermeture de la connexion.

                Connexion.Fermer();
            }
        }

        public override void Supprimer(PassagerParVoyageObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                // Création de la commande personne.

                SqlCommand commandeVoyage = Connexion.CreerCommande(SP_SUPPRIMER_PASSAGER_PAR_VOYAGE, CommandType.StoredProcedure);

                commandeVoyage.Parameters.AddWithValue("@idPersonne", objet.IdPersonne);

                // Ouverture de la connexion.

                Connexion.Ouvrir();

                // Exécution de la commande.

                commandeVoyage.ExecuteNonQuery();

                // fermeture de la connexion.

                Connexion.Fermer();
            }
        }
    }
}
