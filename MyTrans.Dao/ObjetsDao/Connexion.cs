using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Linq;
using System.Data.SqlClient;
using System.Configuration;


namespace MyTrans.Dao.ObjetsDao
{
    public class Connexion : IDisposable
    {
        private SqlConnection connexionBD;

        public SqlConnection ConnexionBdd
        {
            get
            {
                return this.connexionBD;
            }
        }

        // Constructeur
        public Connexion()
        {
            this.Ouvrir();
        }

        // Déclaration d'une variable d'instance pour les transactions.

        private SqlTransaction transaction;

        // La propriété de la transaction.

        public SqlTransaction Transaction 
        {
            get
            {
                return this.transaction;
            }
        }
       
        // Méthode permettant d'ouvrir la connexion

        public void Ouvrir()
        {
            string chaineDeConnexion = ConfigurationManager.ConnectionStrings["myTransConnectionString"].ConnectionString;

            if (string.IsNullOrEmpty(chaineDeConnexion))
            {
                throw new ArgumentNullException("La chaine de connexion n'a pas été définie dans la configuration");
            }

            connexionBD = new SqlConnection(chaineDeConnexion);
            connexionBD.Open();
        }

        // Méthode permettant de fermer la connexion.
         
        public void Fermer()
        {
            if (connexionBD == null)
            {
                throw new InvalidOperationException("La connexion ne peut être fermée : elle n'est pas ouverte");
            }

            connexionBD.Close();
            connexionBD = null;
        }

        // Méthode permettant de libérer toutes les ressources de la connexion.
        // C'est l'implémentation de la méthode Dispose() de IDisposable.
        public void Dispose()
        {
            connexionBD.Dispose();
        }

        // Méthode permettant de créer une commande.

        public SqlCommand CreerCommande()
        {
            return CreerCommande(null);
        }

        // Surcharge de la méthode créer commande avec une requete en paramètre.
    
        public SqlCommand CreerCommande(string requete)
        {
            SqlCommand cmd;
            cmd = connexionBD.CreateCommand();
            cmd.CommandText = requete;
            cmd.CommandType = CommandType.Text;
            cmd.Transaction = transaction;
            return cmd;
        }

        // Surcharge de la méthode créer commande avec une requete 
        // et le type de commande en paramètre.

        public SqlCommand CreerCommande(string requete, CommandType typeCommande)
        {
            SqlCommand cmd;
            cmd = connexionBD.CreateCommand();
            cmd.CommandText = requete;
            cmd.CommandType = typeCommande;
            cmd.Transaction = transaction;
            return cmd;
        }


        // Méthode permettant de démarrer une transaction.

        public void DemarrerTransaction()
        {
            if (transaction != null)
            {
                throw new InvalidOperationException("Une connexion a déjà été démarrée, impossible d'en ouvrir une autre");
            }

            transaction = connexionBD.BeginTransaction();
        }

        // Méthode permettant d'annuler une transaction.

        public void AnnulerTransaction()
        {
            if (transaction == null)
            {
                throw new InvalidOperationException("Aucune transaction n'a été démarrée, impossible de l'annuler");
            }

            transaction.Rollback();
            transaction = null;
        }

        // Méthode permettant de valider une transaction.

        public void ValiderTransaction()
        {
            if (transaction == null)
            {
                throw new InvalidOperationException("Aucune transaction n'a été démarrée, impossible de la valider");
            }

            transaction.Commit();
            transaction = null;
        }
    }
}
