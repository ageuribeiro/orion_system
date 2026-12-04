using System;
using System.Collections.Generic;
using System.Text;

namespace OrionWinForms
{
    public class Connections
    {
        private static string server = @"DESKTOP-8DAFHD7";
        private static string database = "OrionDB";
        private static string user = "sa";
        private static string password = "123456";

        public static string ConnectionString => $"Data Source={server}; Integrated Security=True; Initial Catalog={database}; User ID={user}; Password={password};";
    }
}
