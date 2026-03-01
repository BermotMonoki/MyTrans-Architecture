using System;
using System.Data.SqlClient;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTrans.Dao.Objets;

namespace MyTrans.Dao.ObjetsDao
{
    public class TarificationDao : BaseObjetDao<TarificationObjet>
    {
        private const string FX_NOUVEAU_ID_TARIFICATION = "SELECT [MyTrans].[fx_nouveau_id_tarification] ()";
           
        private const string SP_AJOUTER_TARIFICATION = "[MyTrans].[sp_ajouter_tarification]";

        private const string SP_MODIFIER_TARIFICATION = "[MyTrans].[sp_modifier_tarification]";

        private const string SP_SUPPRIMER_TARIFICATION = "[MyTrans].[sp_supprimer_tarification]";

        private const string REQUETE_CHAMPSDEGRID = "select id_tarification,id_voyage,tarif from MyTrans.Tarification";

        private const string REQUETE_CBXVOYAGE = @"SELECT * FROM MyTrans.Voyage";

        private string idTarification;

        private DataTable tableTarification;

        // Le constructeur.

        public TarificationDao()
        {

        }
        public new string Nouveau()
        {
            Connexion = new Connexion();

            using(SqlConnection connexion = Connexion.ConnexionBdd)
            {
                Connexion.Ouvrir();
                SqlCommand commande = Connexion.CreerCommande(FX_NOUVEAU_ID_TARIFICATION);
                this.idTarification = commande.ExecuteScalar().ToString();
                Connexion.Fermer();
            }
            return this.idTarification;
        }

        public override void Ajouter(TarificationObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                // Création de la commande Tarification.

                SqlCommand commandeTarification = Connexion.CreerCommande(SP_AJOUTER_TARIFICATION, CommandType.StoredProcedure);

                // Passage de paramètres.

                commandeTarification.Parameters.AddWithValue("@idTarification", objet.Id);
                commandeTarification.Parameters.AddWithValue("@idVoyage", objet.IdVoyage);
                commandeTarification.Parameters.AddWithValue("@tarif", objet.Tarif);

                // Ouverture de la connexion.

                Connexion.Ouvrir();

                // Exécution des commandes.

                commandeTarification.ExecuteNonQuery();

                // fermeture de la connexion.

                Connexion.Fermer();
            }
        }

        public override void Modifier(TarificationObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                // Création de la commande véhicule.

                SqlCommand commandeTarification = Connexion.CreerCommande(SP_MODIFIER_TARIFICATION, CommandType.StoredProcedure);

                // Passage de paramètres.

                commandeTarification.Parameters.AddWithValue("@idTarification", objet.Id);
                commandeTarification.Parameters.AddWithValue("@idVoyage", objet.IdVoyage);
                commandeTarification.Parameters.AddWithValue("@tarif", objet.Tarif);

                // Ouverture de la connexion

                Connexion.Ouvrir();

                // Exécution des commandes.

                commandeTarification.ExecuteNonQuery();

                // fermeture de la connexion.

                Connexion.Fermer();
            }
        }

        public override void Supprimer(TarificationObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                // Création de la commande véhicule.

                SqlCommand commandeTarification = Connexion.CreerCommande(SP_SUPPRIMER_TARIFICATION, CommandType.StoredProcedure);

                // Passage de paramètres.

                commandeTarification.Parameters.AddWithValue("@idTarification", objet.Id);

                // Création de la commande avion.

                SqlCommand commandeTrain = Connexion.CreerCommande(SP_SUPPRIMER_TARIFICATION, CommandType.StoredProcedure);

                // Ouverture de la connexion.

                Connexion.Ouvrir();

                // Exécution des commandes.

                commandeTarification.ExecuteNonQuery();

                // fermeture de la connexion.

                Connexion.Fermer();
            }
        }

        public DataSet CbxVoyageFill()
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                Connexion.Ouvrir();
                SqlDataAdapter sqlDtAdapt = new SqlDataAdapter(REQUETE_CBXVOYAGE, connexion);
                sqlDtAdapt.SelectCommand.CommandType = CommandType.Text;
                DataSet ds = new DataSet();
                sqlDtAdapt.Fill(ds, "MyTrans.Voyage");
                Connexion.Fermer();
                return ds;
            }
        }
        public override DataTable ChampsDeGrid()
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                Connexion.Ouvrir();
                SqlCommand commande = Connexion.CreerCommande(REQUETE_CHAMPSDEGRID);
                SqlDataAdapter da = new SqlDataAdapter();
                this.tableTarification = new DataTable();
                commande.Connection = connexion;
                da.SelectCommand = commande;
                da.Fill(tableTarification);
                Connexion.Fermer();
            }
            return this.tableTarification;
        }
    }
}
