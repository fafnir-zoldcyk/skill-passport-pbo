using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace skillpass
{
    internal class Connection
    {
        private const string ConnectionString = "Data Source= MYPCPRO\\SQLEXPRESS; Initial Catalog = koperasi; Integrated Security = True; TrustServerCertificate = True";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
