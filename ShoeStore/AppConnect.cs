using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Configuration;


namespace ShoeStore
{
    
    public static class AppConnect
    {
        // Строка подключения в App.config:
        // <connectionStrings>
        //   <add name="ShoeStore" connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=ShoeStore_Belchew;Integrated Security=True" providerName="System.Data.SqlClient"/>
        // </connectionStrings>
        public static SqlConnection GetConnection()
        {
            string cs = @"Data Source=.\SQLEXPRESS;Initial Catalog=ShoeStore_Belchew;Integrated Security=True";
            return new SqlConnection(cs);
        }
    }
}