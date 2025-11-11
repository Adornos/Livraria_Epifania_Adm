using MySql.Data.MySqlClient;

namespace Livraria_Epifania
{
    internal class Conexao
    {

        public MySqlConnection conectar;
        public string servidor;
        public string database;
        public string usuario;
        public string senha;
        public int porta;


        // Construindo a conexão


        public Conexao()
        {
            inicializar();
        }


        //Inicializar conexão com o sql
        public void inicializar()
        {
            servidor = "127.0.0.1";
            database = "bd_livraria_epifania";
            usuario = "root";
            senha = "";
            porta = 3306; //Retirar para o padrão
            string conexaostring =  $"SERVER={servidor};" +
                                    $"DATABASE={database};" +
                                    $"UID={usuario};" +
                                    $"PASSWORD={senha};" +
                                    $"PORT={porta};";

            conectar = new MySqlConnection(conexaostring);
        }


        // Abrindo a database
        public bool Open()
        {
            try
            {
                conectar.Open();
                return true;
            }
            catch (MySqlException ex)
            {
                switch (ex.Number)
                {
                    case 0:
                        System.Windows.Forms.MessageBox.Show("Não foi possível conectar.");
                        break;
                    case 1045:
                        System.Windows.Forms.MessageBox.Show("Usuário e senha inválidos! Verifique.");
                        break;
                    default:
                        System.Windows.Forms.MessageBox.Show($"Erro: {ex.Number} Código:{ex}");
                        break;
                }
                return false;
            }
        }


        // Fechar conexão
        public bool Close()
        {
            try
            {
                conectar.Close();
                return true;
            }
            catch (MySqlException ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
                return false;
            }
        }

    }
}
