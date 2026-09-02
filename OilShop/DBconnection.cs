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
            string con = @"Data Source=DESKTOP-F4H3GHE;Initial Catalog=Fjt;Integrated Security=True;TrustServerCertificate=True";
          //  string con = @"Data Source=DESKTOP-TMGPO21;Initial Catalog=Fjt;Integrated Security=True;TrustServerCertificate=True";
            return con;
        }
    }
}
