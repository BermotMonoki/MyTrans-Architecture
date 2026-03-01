using System;
using System.Data;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTrans.Dao.ObjetsDao;
using MyTrans.Dao.Objets;

namespace MyTrans.Metier
{
    public class PassagerMetier : IBaseMetier<PassagerMetier>
    {
        // Décalaration des variables d'instances.

        private string idPersonne;

        private string nom;

        private string prenom;

        // Le Constructeur de la classe.

        public PassagerMetier()
        {

        }

        // Les propriétés de chaque variable.

        public string IdPersonne
        {
            get
            {
                return this.idPersonne;
            }
            set
            {
                this.idPersonne = value;
            }
        }

        public string Nom
        {
            get
            {
                return this.nom;
            }
            set
            {
                this.nom = value;
            }
        }

        public string Prenom
        {
            get
            {
                return this.prenom;
            }
            set
            {
                this.prenom = value;
            }
        }


        #region Objet de Mapping

        // // propriété renvoyant un objet de type PassagerObjet.

        private PassagerObjet Objet
        {

            //On déclare donc ces propriétés uniquement en lecture

            get
            {
                PassagerObjet objetPassager = new PassagerObjet();
                objetPassager.Id = this.idPersonne;
                objetPassager.Nom = this.nom;
                objetPassager.Prenom = this.prenom;
                return objetPassager;
            }
        }

        #endregion

        #region Les méthodes d'acces aux données

        PassagerDao passagerDao = new PassagerDao();

        public string Nouveau()
        {
            return passagerDao.Nouveau();
        }

        public void Ajouter(PassagerMetier passagerMetier)
        {
            passagerDao.Ajouter(Objet);
        }

        public void Modifier(PassagerMetier passagerMetier)
        {
            passagerDao.Modifier(Objet);
        }

        public void Supprimer(PassagerMetier passagerMetier)
        {
            passagerDao.Supprimer(Objet);
        }

        public DataTable ChampsDeGrid()
        {
            return passagerDao.ChampsDeGrid();
        }

        public void RechercherPersonne(TextBox txtIdPersonne,TextBox txtNom, TextBox txtPrenom, TextBox txtRecherche, DataGridView listePersonne)
        {
            passagerDao.RechercherPersonne(ref txtIdPersonne, ref txtNom, ref txtPrenom,ref txtRecherche, ref listePersonne);
        }
        #endregion
    }
}
