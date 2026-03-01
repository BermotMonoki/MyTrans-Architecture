using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTrans.Dao.Objets;


namespace MyTrans.Dao.ObjetsDao
{
    public class PassagerDao : BaseObjetDao<PassagerObjet>
    {
        private string idPersonne;

        private DataTable tablePersonne = null;

        private const string REQUETE_SELECT_CHAMPSDEGRID = @"SELECT p.id_personne AS 'Id personne',
                                                           p.nom AS 'Nom',
                                                           p.prenom AS 'Prénom',
                                                           COALESCE(CAST(pil.permis_train AS CHAR),'-') AS 'Permis train',
                                                           COALESCE(CAST(pil.permis_avion AS CHAR),'-') AS 'Permis avion',
                                                           COALESCE(CAST(pil.date_embauche AS CHAR),'-') AS 'Date embauche'
                                                           FROM MyTrans.Personne p 
                                                           LEFT OUTER JOIN MyTrans.passager pa ON pa.id_personne = p.id_personne
                                                           LEFT OUTER JOIN MyTrans.pilote pil ON pil.id_personne = p.id_personne";

        private const string FX_NOUVEAU_ID_PERSONNE = "SELECT [MyTrans].[fx_nouveau_id_personne] ()";

        private const string SP_AJOUTER_PERSONNE = "[MyTrans].[sp_ajouter_personne]";

        private const string SP_AJOUTER_PASSAGER = "[MyTrans].[sp_ajouter_passager]";

        private const string SP_MODIFIER_PERSONNE = "[MyTrans].[sp_modifier_personne]";

        private const string SP_MODIFIER_PASSAGER = "[MyTrans].[sp_modifier_passager]";

        private const string SP_SUPPRIMER_PERSONNE = "[MyTrans].[sp_supprimer_personne]";

        private const string SP_SUPPRIMER_PASSAGER = "[MyTrans].[sp_supprimer_passager]";

        // Le constructeur.

        public PassagerDao()
        {

        }

        public new string Nouveau()
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                Connexion.Ouvrir();
                SqlCommand commande = Connexion.CreerCommande(FX_NOUVEAU_ID_PERSONNE);
                this.idPersonne = commande.ExecuteScalar().ToString();
                Connexion.Fermer();
            }
            return this.idPersonne;
        }

        public override void Ajouter(PassagerObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                // Création de la commande personne.

                SqlCommand commandePersonne = Connexion.CreerCommande(SP_AJOUTER_PERSONNE,CommandType.StoredProcedure);
                
                // Création de la transaction.

                SqlTransaction transaction = Connexion.Transaction;

                commandePersonne.Parameters.AddWithValue("@idPersonne", objet.Id);
                commandePersonne.Parameters.AddWithValue("@nom", objet.Nom);
                commandePersonne.Parameters.AddWithValue("@prenom", objet.Prenom);

                SqlCommand commandePassager = Connexion.CreerCommande(SP_AJOUTER_PASSAGER, CommandType.StoredProcedure);

                commandePassager.Parameters.AddWithValue("@idPersonne", objet.Id);

                // Ouverture de la connexion et démarrage de la transaction.

                Connexion.Ouvrir();
                Connexion.DemarrerTransaction();

                // Fixation des commandes à exécuter dans la transaction.

                commandePersonne.Transaction = transaction;
                commandePassager.Transaction = transaction;

                // Exécution des commandes.

                commandePersonne.ExecuteNonQuery();
                commandePassager.ExecuteNonQuery();

                // Validation de la transaction et fermeture de la connexion.

                Connexion.ValiderTransaction();
                Connexion.Fermer();
            }
        }

        public override void Modifier(PassagerObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                SqlCommand commandePersonne = Connexion.CreerCommande(SP_MODIFIER_PERSONNE, CommandType.StoredProcedure);
                
                // Création de la transaction.

                SqlTransaction transaction = Connexion.Transaction;

                commandePersonne.Parameters.AddWithValue("@idPersonne", objet.Id);
                commandePersonne.Parameters.AddWithValue("@nom", objet.Nom);
                commandePersonne.Parameters.AddWithValue("@prenom", objet.Prenom);

                SqlCommand commandePassager = Connexion.CreerCommande(SP_MODIFIER_PASSAGER, CommandType.StoredProcedure);

                commandePassager.Parameters.AddWithValue("@idPersonne", objet.Id);

                // Ouverture de la connexion et démarrage de la transaction.

                Connexion.Ouvrir();
                Connexion.DemarrerTransaction();

                // Fixation des commandes à exécuter dans la transaction.

                commandePersonne.Transaction = transaction;
                commandePassager.Transaction = transaction;

                // Exécution des commandes.

                commandePersonne.ExecuteNonQuery();
                commandePassager.ExecuteNonQuery();


                // Validation de la transaction et fermeture de la connexion.

                Connexion.ValiderTransaction();
                Connexion.Fermer();
            }
        }

        public override void Supprimer(PassagerObjet objet)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
               SqlCommand commandePersonne = Connexion.CreerCommande(SP_SUPPRIMER_PERSONNE, CommandType.StoredProcedure);
               
               // Création de la transaction.

               SqlTransaction transaction = Connexion.Transaction;

               // Création des commandes à exécuter dans la transaction.

               commandePersonne.Parameters.AddWithValue("@idPersonne", objet.Id);

               SqlCommand commandePassager = Connexion.CreerCommande(SP_SUPPRIMER_PASSAGER, CommandType.StoredProcedure);

               commandePassager.Parameters.AddWithValue("@idPersonne", objet.Id);

               // Ouverture de la connexion et démarrage de la transaction.

               Connexion.Ouvrir();
               Connexion.DemarrerTransaction();

               // Fixation des commandes à exécuter dans la transaction.

               commandePersonne.Transaction = transaction;
               commandePassager.Transaction = transaction;

               // Exécution des commandes.

               commandePersonne.ExecuteNonQuery();
               commandePassager.ExecuteNonQuery();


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
                this.tablePersonne = new DataTable();
                commande.Connection = connexion;
                da.SelectCommand = commande;
                da.Fill(tablePersonne);
                Connexion.Fermer();
            }
            return this.tablePersonne;
        }

        // Méthode permettant de rechercher une personne sur base de son Id, nom ou prrénom.
        public void RechercherPersonne(ref TextBox txtIdPersonne,ref TextBox txtNom,ref TextBox txtPrenom, ref TextBox txtRecherche,ref DataGridView listePersonne)
        {
            Connexion = new Connexion();

            using (SqlConnection connexion = Connexion.ConnexionBdd)
            {
                SqlCommand commande = new SqlCommand("SELECT id_personne as [ID Personne]," +
                                                     "nom as [Nom]," +
                                                     "prenom as [Prénom] " +
                                                     "FROM MyTrans.Personne " +
                                                     "WHERE id_personne LIKE '" + txtRecherche.Text + "%' OR " +
                                                                   "nom LIKE '" + txtRecherche.Text + "%' OR " +
                                                                "prenom LIKE '" + txtRecherche.Text + "%'",connexion);
                Connexion.Ouvrir();
                SqlDataAdapter da = new SqlDataAdapter();
                DataTable dt = new DataTable();
                da.SelectCommand = commande;
                da.Fill(dt);
                SqlDataReader reader;
                reader = commande.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        txtIdPersonne.Text = reader.GetValue(0).ToString();
                        txtNom.Text = reader.GetValue(1).ToString();
                        txtPrenom.Text = reader.GetValue(2).ToString();
                    }
                }
                listePersonne.AutoGenerateColumns = true;
                listePersonne.DataSource = dt;
                reader.Close();
            }
        }
    }
}
