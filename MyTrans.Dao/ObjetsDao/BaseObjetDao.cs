using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text;
using MyTrans.Dao.Objets;

namespace MyTrans.Dao.ObjetsDao
{
    public abstract class BaseObjetDao<TObjet> :BaseDao  
        where TObjet : BaseObjet
    {
        public virtual string Nouveau()
        {
            return "idObjet";
        }
        public abstract void Ajouter(TObjet objet);

        public abstract void Modifier(TObjet objet);

        public abstract void Supprimer(TObjet objet);

        public virtual DataTable ChampsDeGrid()
        {
            return new DataTable();
        }
    }
}
