using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTrans.Dao.ObjetsDao;
using MyTrans.Dao.Objets;


namespace MyTrans.Metier
{
    public class AvionMetier : IBaseMetier<AvionMetier>
    {
        // Décalaration des variables d'instances.

        private string idVehicule;

        private int poids;

        private int nombrePassagers;

        private int capaciteReservoir;

        // Le Constructeur de la classe.

        public AvionMetier()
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

        public int CapaciteReservoir
        {
            get
            {
                return this.capaciteReservoir;
            }
            set
            {
                this.capaciteReservoir = value;
            }
        }

        #region Objet de Mapping

        // // propriété renvoyant un objet de type AvionObjet

        private AvionObjet Objet
        {

           //On déclare donc ces propriétés uniquement en lecture

            get
            {
                AvionObjet objetAvion = new AvionObjet();
                objetAvion.Id = this.idVehicule;
                objetAvion.Poids = this.poids;
                objetAvion.NombrePassagers = this.nombrePassagers;
                objetAvion.CapaciteReservoir = this.capaciteReservoir;
                return objetAvion;
            }
        }

        #endregion

        #region Les méthodes d'acces aux données

        AvionDao avionDao = new AvionDao();

        public void Ajouter(AvionMetier avionMetier)
        {
            avionDao.Ajouter(Objet);
        }

        public void Modifier(AvionMetier avionMetier)
        {
            avionDao.Modifier(Objet);
        }

        public void Supprimer(AvionMetier avionMetier)
        {
            avionDao.Supprimer(Objet);
        }

        #endregion
    }
}
