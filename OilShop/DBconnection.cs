using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OilShop
{
    class DBconnection
    {
        public string MyConnection()
        {
            string con = @"Data Source=.;Initial Catalog=Factory;Integrated Security=True;TrustServerCertificate=True";
            return con;
        }
    }
}
