using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Linq;

namespace MyTrans.Dao.ObjetsDao
{
    public abstract class BaseDao
    {
        public Connexion Connexion;
        public BaseDao()
        {

        }
    }
}
