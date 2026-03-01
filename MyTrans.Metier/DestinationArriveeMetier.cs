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
    public class DestinationArriveeMetier : IBaseMetier<DestinationArriveeMetier>
    {
        // Décalaration des variables d'instances.

        private string idDestination;

        private string libelleDestination;

        // Le Constructeur de la classe.

        public DestinationArriveeMetier()
        {

        }

        // Les propriétés de chaque variable.

        public string IdDestination
        {
            get
            {
                return this.idDestination;
            }
            set
            {
                this.idDestination = value;
            }
        }

        public string LibelleDestination
        {
            get
            {
                return this.libelleDestination;
            }
            set
            {
                this.libelleDestination = value;
            }
        }

        #region Objet de Mapping

        // propriété renvoyant un objet de type PassagerObjet.

        private DestinationArriveeObjet Objet
        {

            //On déclare donc ces propriétés uniquement en lecture

            get
            {
                DestinationArriveeObjet objetDestinationArrivee = new DestinationArriveeObjet();
                objetDestinationArrivee.Id = this.idDestination;
                objetDestinationArrivee.LibelleDestination = this.libelleDestination;
                return objetDestinationArrivee;
            }
        }

        #endregion

        #region Les méthodes d'acces aux données

        DestinationArriveeDao destinationArriveeDao = new DestinationArriveeDao();

        public string Nouveau()
        {
            return destinationArriveeDao.Nouveau();
        }

        public void Ajouter(DestinationArriveeMetier destinationArriveeMetier)
        {
            destinationArriveeDao.Ajouter(Objet);
        }

        public void Modifier(DestinationArriveeMetier destinationArriveeMetier)
        {
            destinationArriveeDao.Modifier(Objet);
        }

        public void Supprimer(DestinationArriveeMetier destinationArriveeMetier)
        {
            destinationArriveeDao.Supprimer(Objet);
        }

        #endregion
    }
}
