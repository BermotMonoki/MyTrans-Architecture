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
    public class VoyageMetier : IBaseMetier<VoyageMetier>
    {
        private string idVoyage;

        private string idVehicule;

        private string idPassager;

        private string idPilote;

        private string idDestinationDepart;

        private string idDestinationArrivee;

        private string heureDepart;

        private int duree;

        public VoyageMetier()
        {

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

        public string IdVehicule
        {
            get
            {
                return this.idVehicule;
            }
            set
            {
                this.idVehicule = value;
            }
        }

        public string IdPassager
        {
            get
            {
                return this.idPassager;
            }
            set
            {
                this.idPassager = value;
            }
        }

        public string IdPilote
        {
            get
            {
                return this.idPilote;
            }
            set
            {
                this.idPilote = value;
            }
        }
        public string IdDestinationDepart
        {
            get
            {
                return this.idDestinationDepart;
            }
            set
            {
                this.idDestinationDepart = value;
            }
        }

        public string IdDestinationArrivee
        {
            get
            {
                return this.idDestinationArrivee;
            }
            set
            {
                this.idDestinationArrivee = value;
            }
        }

        public string HeureDepart
        {
            get
            {
                return this.heureDepart;
            }
            set
            {
                this.heureDepart = value;
            }
        }

        public int Duree
        {
            get
            {
                return this.duree;
            }
            set
            {
                this.duree = value;
            }
        }

        #region objet de mapping

        private VoyageObjet Objet
        {
            get
            {
                VoyageObjet objetVoyage = new VoyageObjet();
                objetVoyage.Id = this.idVoyage;
                objetVoyage.IdVehicule = this.idVehicule;
                objetVoyage.IdPassager = this.idPassager;
                objetVoyage.IdPilote = this.idPilote;
                objetVoyage.IdDestinationDepart = this.idDestinationDepart;
                objetVoyage.IdDestinationArrivee = this.idDestinationArrivee;
                objetVoyage.HeureDepart = this.heureDepart;
                objetVoyage.Duree = this.duree;
                return objetVoyage;
            }
        }

        #endregion

        #region Méthodes d'accès aux données.

        VoyageDao voyageDao = new VoyageDao();

        public string Nouveau()
        {
            return voyageDao.Nouveau();
        }

        public void Ajouter(VoyageMetier voyageMetier)
        {
            voyageDao.Ajouter(Objet);
        }

        public void Modifier(VoyageMetier voyageMetier)
        {
            voyageDao.Modifier(Objet);
        }

        public void Supprimer(VoyageMetier voyageMetier)
        {
            voyageDao.Supprimer(Objet);
        }

        public DataTable ChampsDeGrid()
        {
            return voyageDao.ChampsDeGrid();
        }

        public DataSet CheckedListBoxListePassagerFill()
        {
            return voyageDao.CheckedListBoxListePassagerFill();
        }

        public DataSet CheckedListBoxListePiloteFill()
        {
            return voyageDao.checkedListBoxListePiloteFill();
        }

        public DataSet CbxVehiculeFill()
        {
            return voyageDao.CbxVehiculeFill();
        }

        public DataSet CbxDestinationDepartFill()
        {
            return voyageDao.CbxDestinationDepartFill();
        }

        public DataSet CbxDestinationArriveeFill()
        {
            return voyageDao.CbxDestinationArriveeFill();
        }

        public string GetIdPassager(string prenom, string nom)
        {
            return voyageDao.GetIdPassager(prenom, nom);
        }

        public string GetIdPilote(string prenom, string nom)
        {
            return voyageDao.GetIdPilote(prenom, nom);
        }

        public string GetIdDestinationDepart(string libelleDestination)
        {
            return voyageDao.GetIdDestinationDepart(libelleDestination);
        }

        public string GetIdDestinationArrivee(string libelleDestination)
        {
            return voyageDao.GetIdDestinationArrivee(libelleDestination);
        }
        #endregion

    }
}
