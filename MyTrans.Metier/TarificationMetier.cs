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
    public class TarificationMetier : IBaseMetier<TarificationMetier>
    {
        private string idTarification;

        private string idVoyage;

        private float tarif;

        // Le Constructeur de la classe.

        public TarificationMetier()
        {

        }

        // Les propriétés de chaque variable.

        public string IdTarification
        {
            get
            {
                return this.idTarification;
            }
            set
            {
                this.idTarification = value;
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

        public float Tarif
        {
            get
            {
                return this.tarif;
            }
            set
            {
                this.tarif = value;
            }
        }


        #region Objet de Mapping

        // // propriété renvoyant un objet de type AvionObjet

        private TarificationObjet Objet
        {

            //On déclare donc ces propriétés uniquement en lecture

            get
            {
                TarificationObjet objetTarification = new TarificationObjet();
                objetTarification.Id = this.idTarification;
                objetTarification.IdVoyage = this.idVoyage;
                objetTarification.Tarif = this.tarif;
                return objetTarification;
            }
        }

        #endregion

        #region Les méthodes d'acces aux données

        TarificationDao tarificationDao = new TarificationDao();
        public string Nouveau()
        {
            return tarificationDao.Nouveau();
        }

        public void Ajouter(TarificationMetier tarificationMetier)
        {
            tarificationDao.Ajouter(Objet);
        }

        public void Modifier(TarificationMetier tarificationMetier)
        {
            tarificationDao.Modifier(Objet);
        }

        public void Supprimer(TarificationMetier tarificationMetier)
        {
            tarificationDao.Supprimer(Objet);
        }

        public DataSet CbxVoyageFill()
        {
            return tarificationDao.CbxVoyageFill();
        }
        public DataTable Champsdegrid()
        {
            return tarificationDao.ChampsDeGrid();
        }
        #endregion
    }
}

