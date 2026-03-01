using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTrans.Dao.Objets
{
    public abstract class PersonneObjet : BaseObjet
    {
        public string Nom { get; set; }
        public string Prenom { get; set; }
    }
}
