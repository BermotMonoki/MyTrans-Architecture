using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTrans.Dao;
using MyTrans.Dao.Objets;

namespace MyTrans.Metier
{
    public interface IBaseMetier<TMetier>
    {
        void Ajouter(TMetier metier);

        void Modifier(TMetier metier);

        void Supprimer(TMetier metier);
    }
}
