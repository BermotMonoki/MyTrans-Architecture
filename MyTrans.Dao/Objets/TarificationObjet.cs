using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTrans.Dao.Objets
{
    public class TarificationObjet : BaseObjet
    {
        public string IdVoyage { get; set; }
        public float Tarif { get; set; }
    }
}
