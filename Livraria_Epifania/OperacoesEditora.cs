using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Threading.Tasks;

using MySql.Data.MySqlClient;

namespace Livraria_Epifania
{
    internal class OperacoesEditora : Conexao
    {
        public int? Id { get; set; } // opcional, para atualização
        public string? Nome { get; set; }
        //public string Cnpj { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        
        public void insert_Editora()
        {
            try
            {

                if (!Open()) return;

                string queryInsertLivro = @"INSERT INTO livro (nome,telefone,email) 
                                    VALUES (@nome,@telefone, @Email));
                                    SELECT LAST_INSERT_ID();";

                MySqlCommand cmd = new MySqlCommand(queryInsertLivro, conectar);
                cmd.Parameters.AddWithValue("@nome", Nome);
                cmd.Parameters.AddWithValue("@Telefone", Telefone);
                cmd.Parameters.AddWithValue("@Email", Email);
                

                int novoIdLivro = Convert.ToInt32(cmd.ExecuteScalar());

                MessageBox.Show("Usuário cadastrado com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
            finally
            {
                Close();
            }
        }

        public DataTable consultar_Editora()
        {
            DataTable table = new DataTable();
            try
            {
                if (!Open())
                {
                    throw new Exception("Não foi possível conectar ao banco de dados.");
                }
                string queryConsultar = "SELECT * FROM editora WHERE nome like @nome";
                MySqlCommand cmd = new MySqlCommand(queryConsultar, conectar);
                cmd.Parameters.AddWithValue("@nome", Nome);
                MySqlDataReader reader = cmd.ExecuteReader();

                

                if (reader.Read())
                {
                    table.Load(reader);
                } else
                {
                    MessageBox.Show("Nenhuma editora encontrada.");
                }

                    reader.Close();
                MessageBox.Show("Nenhuma editora não encontrada.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
            finally
            {
                Close();
            }

            return table;
        }
        public void deletar_Editora()
        {
            try
            {
                if (!Open()) return;
                string queryDelete = "DELETE FROM editora WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(queryDelete, conectar);
                cmd.Parameters.AddWithValue("@id", Id);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Editora deletada com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
            finally
            {
                Close();
            }
        }
        public void limpar_Campos()
        {
            Id = null;
            Nome = string.Empty;
            Telefone = string.Empty;
            Email = string.Empty;
        }
    }
}
