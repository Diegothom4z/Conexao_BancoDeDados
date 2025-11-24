
using MySql.Data.MySqlClient;

namespace Conexão_BancoDeDados.Utilitarios
{
    internal class Conexao
    {
        /*Constante com os dados de conexão. como senha e banco de dados*/
        private const string strconexao =
            "server=localhost;port=3360;uid=root;pwd=root;database=fitnesstraining";

        public static MySqlConnection Conectar()
        {
            //cria um novo objeto de conexão usando a string de
            //conexão definida
            MySqlConnection conexao = new MySqlConnection(strconexao);
            try
            {
                //Tenta abrir a conexão com o banco de dados
                conexao.Open();
                return conexao;
            }
            catch (Exception ex)
            {
                //Caso ocorra algum erro ao conectar, lança a exceção
                throw new Exception(ex.Message);
            }
        }
    }
}


//teste de alteração para commit n ogit hub