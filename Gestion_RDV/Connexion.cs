using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Gestion_RDV
{
    internal class Connexion
    {
        public static MySqlConnection GetConnection()
        {
            string connectionString = "Server=localhost;Database=gestion_rdv;Uid=root;Pwd=;Charset=utf8;";

            MySqlConnection connection = new MySqlConnection(connectionString);
            
            return connection;
        }
        
    }
}
