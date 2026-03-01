using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTrans.Dao.Objets;
using MyTrans.Dao.ObjetsDao;

namespace MyTrans.Metier
{
    public class PassagerParVoyageMetier : IBaseMetier<PassagerParVoyageMetier>
    {
        private string idPersonne;

        private string idVoyage;

        public PassagerParVoyageMetier() { }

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

        public string IdVoyage
        {
            get
            {
                return this.idVoyage;
            }
            set
            {
                this.idVoyage = value;
            }
        }

        #region Objet de Mapping
        private PassagerParVoyageObjet Objet
        {
            get
            {
                PassagerParVoyageObjet passagerParVoyageObjet = new PassagerParVoyageObjet();
                passagerParVoyageObjet.IdPersonne = this.idPersonne;
                passagerParVoyageObjet.IdVoyage = this.IdVoyage;
                return passagerParVoyageObjet;
            }
        }
        #endregion

        #region Méthodes d'accès aux données

        PassagerParVoyageDao passagerParVoyageDao = new PassagerParVoyageDao();

        public void Ajouter(PassagerParVoyageMetier passagerParVoyageMetier)
        {
            passagerParVoyageDao.Ajouter(Objet);
        }

        public void Modifier(PassagerParVoyageMetier passagerParVoyageMetier)
        {
            passagerParVoyageDao.Modifier(Objet);
        }

        public void Supprimer(PassagerParVoyageMetier passagerParVoyageMetier)
        {
            passagerParVoyageDao.Supprimer(Objet);
        }

        #endregion
    }
}
