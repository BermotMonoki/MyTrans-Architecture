using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTrans.Dao.Objets
{
    public class PiloteObjet : PersonneObjet
    {
        public string PermisTrain { get; set; }
        public string PermisAvion { get; set; }
        public DateTime DateEmbauche { get; set; }
        public string Photo { get; set; }
    }
}
