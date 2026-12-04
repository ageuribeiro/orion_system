using System;
using System.Data;
using System.Data.SqlClient;

namespace OrionWinForms
{
    public static class Database
    {
        public static SqlConnection CriarConexao()
        {
            return new SqlConnection(Connections.ConnectionString);
        }

        public static DataTable ExecutarConsulta(string query)
        {
            var tabela = new DataTable();
            using (var conexao = CriarConexao())
            using (var command = new SqlCommand(query, conexao))
            using (var adapter = new SqlDataAdapter(command))
            {
                conexao.Open();
                adapter.Fill(tabela);
            }
            return tabela;
        }
    }
}
