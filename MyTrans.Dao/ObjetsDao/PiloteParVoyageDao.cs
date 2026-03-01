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
    public class PiloteParVoyageDao : BaseObjetDao<PiloteParVoyageObjet>
    {
        private const string SP_AJOUTER_PILOTE_PAR_VOYAGE = "[MyTrans].[sp_ajouter_Pilote_par_voyage]";

        private const string SP_MODIFIER_PILOTE_PAR_VOYAGE = "[MyTrans].[sp_modifier_Pilote_par_voyage]";

        private const string SP_SUPPRIMER_PILOTE_PAR_VOYAGE = "[MyTrans].[sp_supprimer_Pilote_par_voyage]";

        public PiloteParVoyageDao()
        {
        }
        public override void Ajouter(PiloteParVoyageObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                // Création de la commande personne.

                SqlCommand commandeVoyage = Connexion.CreerCommande(SP_AJOUTER_PILOTE_PAR_VOYAGE, CommandType.StoredProcedure);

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

        public override void Modifier(PiloteParVoyageObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                // Création de la commande personne.

                SqlCommand commandeVoyage = Connexion.CreerCommande(SP_MODIFIER_PILOTE_PAR_VOYAGE, CommandType.StoredProcedure);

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

        public override void Supprimer(PiloteParVoyageObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                // Création de la commande personne.

                SqlCommand commandeVoyage = Connexion.CreerCommande(SP_SUPPRIMER_PILOTE_PAR_VOYAGE, CommandType.StoredProcedure);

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
