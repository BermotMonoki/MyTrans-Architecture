using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTrans.Dao.Objets;
using MyTrans.Dao.ObjetsDao;

namespace MyTrans.Metier
{
    public class DestinationDepartMetier : IBaseMetier<DestinationDepartMetier>
    {
        // Décalaration des variables d'instances.

        private string idDestination;

        private string libelleDestination;

        // Le Constructeur de la classe.

        public DestinationDepartMetier() { }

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

        private DestinationDepartObjet Objet
        {

            //On déclare donc ces propriétés uniquement en lecture

            get
            {
                DestinationDepartObjet objetDestinationDepart = new DestinationDepartObjet();
                objetDestinationDepart.Id = this.idDestination;
                objetDestinationDepart.LibelleDestination = this.libelleDestination;
                return objetDestinationDepart;
            }
        }

        #endregion

        #region Les méthodes d'acces aux données

        DestinationDepartDao destinationDepartDao = new DestinationDepartDao();

        public string Nouveau()
        {
            return destinationDepartDao.Nouveau();
        }

        public void Ajouter(DestinationDepartMetier destinationDepartMetier)
        {
            destinationDepartDao.Ajouter(Objet);
        }

        public void Modifier(DestinationDepartMetier destinationDepartMetier)
        {
            destinationDepartDao.Modifier(Objet);
        }

        public void Supprimer(DestinationDepartMetier destinationDepartMetier)
        {
            destinationDepartDao.Supprimer(Objet);
        }

        public DataTable ChampsDeGrid()
        {
            return destinationDepartDao.ChampsDeGrid();
        }

        #endregion
    }
}
