using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kopiStore.Service
{
    public static class DatabaseService
    {
        private static readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=CoffeeStoreDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}

