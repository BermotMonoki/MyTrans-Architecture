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
    public class TrainMetier : IBaseMetier<TrainMetier>
    {
        // Décalaration des variables d'instances.

        private string idVehicule;

        private int poids;

        private int nombrePassagers;

        private int nombreWagons;

        // Le Constructeur de la classe.

        public TrainMetier()
        {

        }

        // Les propriétés de chaque variable.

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

        public int Poids
        {
            get
            {
                return this.poids;
            }
            set
            {
                this.poids = value;
            }
        }

        public int NombrePassagers
        {
            get
            {
                return this.nombrePassagers;
            }
            set
            {
                this.nombrePassagers = value;
            }
        }

        public int NombreWagons
        {
            get
            {
                return this.nombreWagons;
            }
            set
            {
                this.nombreWagons = value;
            }
        }

        #region Objet de Mapping

        // // propriété renvoyant un objet de type TrainObjet.

        private TrainObjet Objet
        {

           //On déclare donc ces propriétés uniquement en lecture

            get
            {
                TrainObjet objetTrain = new TrainObjet();
                objetTrain.Id = this.idVehicule;
                objetTrain.Poids = this.poids;
                objetTrain.NombrePassagers = this.nombrePassagers;
                objetTrain.NombreWagons = this.nombreWagons;
                return objetTrain;
            }
        }

        #endregion

        #region Les méthodes d'acces aux données

        TrainDao trainDao = new TrainDao();

        public string Nouveau()
        {
            return trainDao.Nouveau();
        }

        public void Ajouter(TrainMetier trainMetier)
        {
            trainDao.Ajouter(Objet);
        }

        public void Modifier(TrainMetier trainMetier)
        {
            trainDao.Modifier(Objet);
        }

        public void Supprimer(TrainMetier trainMetier)
        {
            trainDao.Supprimer(Objet);
        }

        public DataTable ChampsDeGrid() 
        {
            return trainDao.ChampsDeGrid();
        }

        #endregion
    }
}
