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
    public class PiloteParVoyageMetier : IBaseMetier<PiloteParVoyageMetier>
    {
        private string idPersonne;

        private string idVoyage;

        public PiloteParVoyageMetier()
        {

        }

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
        private PiloteParVoyageObjet Objet
        {
            get
            {
                PiloteParVoyageObjet piloteParVoyageObjet = new PiloteParVoyageObjet();
                piloteParVoyageObjet.IdPersonne = this.idPersonne;
                piloteParVoyageObjet.IdVoyage = this.IdVoyage;
                return piloteParVoyageObjet;
            }
        }
        #endregion

        #region Méthodes d'accès aux données

        PiloteParVoyageDao piloteParVoyageDao = new PiloteParVoyageDao();

        public void Ajouter(PiloteParVoyageMetier piloteParVoyageMetier)
        {
            piloteParVoyageDao.Ajouter(Objet);
        }

        public void Modifier(PiloteParVoyageMetier piloteParVoyageMetier)
        {
            piloteParVoyageDao.Modifier(Objet);
        }

        public void Supprimer(PiloteParVoyageMetier piloteParVoyageMetier)
        {
            piloteParVoyageDao.Supprimer(Objet);
        }

        #endregion
    }
}
