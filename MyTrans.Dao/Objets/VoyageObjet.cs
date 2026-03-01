using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTrans.Dao.Objets
{
    public class VoyageObjet : BaseObjet
    {
        public string IdVehicule { get; set; }
        public string IdPassager { get; set; }
        public string IdPilote { get; set; }
        public string IdDestinationDepart { get; set; }
        public string IdDestinationArrivee { get; set; }
        public string HeureDepart { get; set; }
        public int Duree { get; set; }
    }
}
