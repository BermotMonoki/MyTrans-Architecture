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
    public class TrainDao : BaseObjetDao<TrainObjet>
    {
        private string idVehicule;

        private DataTable tableVehicule = null;

        // declaration de la variable permettant de selectionner les champs du DataGridView.

        private const string REQUETE_SELECT_CHAMPSDEGRID = @"SELECT v.id_vehicule AS 'Id véhicule',
                                                           v.poids AS 'Poids',
                                                           v.nombre_passagers AS 'Nombre de passagers',
                                                           COALESCE(CAST(a.capacite_reservoir AS CHAR),'-') AS 'Capacité du reservoir',
                                                           COALESCE(CAST(t.nombre_wagons AS CHAR),'-') AS 'Nombre de wagons'
                                                           FROM MyTrans.Vehicule v 
                                                           LEFT OUTER JOIN MyTrans.Avion a ON a.id_vehicule = v.id_vehicule
                                                           LEFT OUTER JOIN MyTrans.Train t ON t.id_vehicule = v.id_vehicule";

        private const string FX_NOUVEAU_ID_VEHICULE = "SELECT [MyTrans].[fx_nouveau_id_vehicule] ()";

        private const string SP_AJOUTER_VEHICULE = "[MyTrans].[sp_ajouter_vehicule]";

        private const string SP_AJOUTER_TRAIN = "[MyTrans].[sp_ajouter_train]";

        private const string SP_MODIFIER_VEHICULE = "[MyTrans].[sp_modifier_vehicule]";

        private const string SP_MODIFIER_TRAIN = "[MyTrans].[sp_modifier_train]";

        private const string SP_SUPPRIMER_VEHICULE = "[MyTrans].[sp_supprimer_vehicule]";

        private const string SP_SUPPRIMER_TRAIN = "[MyTrans].[sp_supprimer_train]";

        // Le constructeur.

        public TrainDao()
        {

        }
        
        // Méthode permettant de générer un nouveau IdVéhicule.
        public new string Nouveau()
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                Connexion.Ouvrir();
                SqlCommand commande = Connexion.CreerCommande(FX_NOUVEAU_ID_VEHICULE);
                this.idVehicule = commande.ExecuteScalar().ToString();
                Connexion.Fermer();
            }
            return this.idVehicule;
        }

        public override void Ajouter(TrainObjet objet)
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

                // Création de la commande train.

                SqlCommand commandeTrain = Connexion.CreerCommande(SP_AJOUTER_TRAIN, CommandType.StoredProcedure);

                commandeTrain.Parameters.AddWithValue("@idVehicule", objet.Id);
                commandeTrain.Parameters.AddWithValue("@nombreWagons", objet.NombreWagons);

                // Ouverture de la connexion et démarrage de la transaction.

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

        public override void Modifier(TrainObjet objet)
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

                // Création de la commande train.

                SqlCommand commandeTrain = Connexion.CreerCommande(SP_MODIFIER_TRAIN, CommandType.StoredProcedure);

                commandeTrain.Parameters.AddWithValue("@idVehicule", objet.Id);
                commandeTrain.Parameters.AddWithValue("@nombreWagons", objet.NombreWagons);

                // Ouverture de la connexion et démarrage de la transaction.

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

        public override void Supprimer(TrainObjet objet)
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

                // Création de la commande train.

                SqlCommand commandeTrain = Connexion.CreerCommande(SP_SUPPRIMER_TRAIN, CommandType.StoredProcedure);

                // Passage de paramètres.

                commandeTrain.Parameters.AddWithValue("@idVehicule", objet.Id);

                // Démarrage de la transaction.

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

        public override DataTable ChampsDeGrid()
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                Connexion.Ouvrir();
                SqlCommand commande = Connexion.CreerCommande(REQUETE_SELECT_CHAMPSDEGRID);
                SqlDataAdapter da = new SqlDataAdapter();
                this.tableVehicule = new DataTable();
                commande.Connection = connexion;
                da.SelectCommand = commande;
                da.Fill(tableVehicule);
                Connexion.Fermer();
            }
            return this.tableVehicule;
        }
    }
}
