using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTrans.Dao.ObjetsDao;
using MyTrans.Dao.Objets;

namespace MyTrans.Metier
{
    public class PiloteMetier : IBaseMetier<PiloteMetier>
    {
        // Décalaration des variables d'instances.

        private string idPersonne;

        private string nom;

        private string prenom;

        private string permisTrain;

        private string permisAvion;

        private DateTime dateEmbauche;

        private string photo;

        // Le Constructeur de la classe.

        public PiloteMetier()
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

        public string PermisTrain
        {
            get
            {
                return this.permisTrain;
            }
            set
            {
                this.permisTrain = value;
            }
        }

        public string PermisAvion
        {
            get
            {
                return this.permisAvion;
            }
            set
            {
                this.permisAvion = value;
            }
        }

        public DateTime DateEmbauche
        {
            get
            {
                return this.dateEmbauche;
            }
            set
            {
                this.dateEmbauche = value;
            }
        }

        public string Photo
        {
            get
            {
                return this.photo;
            }
            set
            {
                this.photo = value;
            }
        }

        #region Objet de Mapping

        // propriété renvoyant un objet de type PiloteObjet.

        private PiloteObjet Objet
        {
            //On déclare donc ces propriétés uniquement en lecture

            get
            {
                PiloteObjet objetPilote = new PiloteObjet();
                objetPilote.Id = this.idPersonne;
                objetPilote.Nom = this.nom;
                objetPilote.Prenom = this.prenom;
                objetPilote.PermisTrain = this.permisTrain;
                objetPilote.PermisAvion = this.permisAvion;
                objetPilote.DateEmbauche = this.dateEmbauche;
                objetPilote.Photo = this.photo;
                return objetPilote;
            }
        }

        #endregion

        #region Les méthodes d'acces aux données

        PiloteDao piloteDao = new PiloteDao();

        public void Ajouter(PiloteMetier PiloteMetier)
        {
            piloteDao.Ajouter(Objet);
        }

        public void Modifier(PiloteMetier PiloteMetier)
        {
            piloteDao.Modifier(Objet);
        }

        public void Supprimer(PiloteMetier PiloteMetier)
        {
            piloteDao.Supprimer(Objet);
        }

        #endregion
    }
}
