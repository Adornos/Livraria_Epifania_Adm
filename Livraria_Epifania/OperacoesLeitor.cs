using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Threading.Tasks;

using MySql.Data.MySqlClient;

namespace Livraria_Epifania
{
    internal class OperacoesLeitor : Conexao
    {
        public int? Id { get; set; } // opcional, para atualização
        public string? Nome { get; set; }
        public string? Email { get; set; }
        public string? Senha { get; set; }
        public string? Data { get; set; }
        public string? Telefone { get; set; }
        public int? Cpf { get; set; }
        public string? Estado { get; set; }
        public string? Cidade { get; set; }
        public string? Bairro { get; set; }
        public string? Rua { get; set; }
        public int? NumeroCasa { get; set; }
        public string? Complemento { get; set; }
        public void insert_Leitor()
        {
            try
            {

                if (!Open()) return;

                string queryInsertLivro = @"INSERT INTO livro (nome, email,senha, data, telefone, cpf, estado, cidade, bairro, rua, numeroCasa,complemento) 
                                    VALUES (@nome,@email,@senha, @data, @telefone, @cpf, @estado, @cidade, @bairro, @rua, @numero_casa, @complemento);
                                    SELECT LAST_INSERT_ID();";

                MySqlCommand cmd = new MySqlCommand(queryInsertLivro, conectar);
                cmd.Parameters.AddWithValue("@nome", Nome);
                cmd.Parameters.AddWithValue("@email", Email);
                cmd.Parameters.AddWithValue("@senha", Senha);
                cmd.Parameters.AddWithValue("@data", Data);
                cmd.Parameters.AddWithValue("@telefone", Telefone);
                cmd.Parameters.AddWithValue("@cpf", Cpf);
                cmd.Parameters.AddWithValue("@estado", Estado);
                cmd.Parameters.AddWithValue("@cidade", Cidade);
                cmd.Parameters.AddWithValue("@bairro", Bairro);
                cmd.Parameters.AddWithValue("@rua", Rua);
                cmd.Parameters.AddWithValue("@numero_casa", NumeroCasa);
                cmd.Parameters.AddWithValue("complemento", Complemento); // id da editora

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
       
        public void Delete_Leitor()
        {
            try
            {
                if (!Open()) return;
                string queryDeleteLeitor = "DELETE FROM leitor WHERE id = @id;";
                MySqlCommand cmd = new MySqlCommand(queryDeleteLeitor, conectar);
                cmd.Parameters.AddWithValue("@id", Id);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Usuário deletado com sucesso!");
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

        public void limpar_campos()
        {
            Id = 0;
            Nome = string.Empty;
            Email = string.Empty;
            Senha = string.Empty;
            Data = string.Empty;
            Telefone = string.Empty;
            Cpf = 0;
            Estado = string.Empty;
            Cidade = string.Empty;
            Bairro = string.Empty;
            Rua = string.Empty;
            NumeroCasa = 0;
            Complemento = string.Empty;
        }
        public DataTable consultar_Leitor()
        {
            DataTable table = new DataTable();

            try
            {
                if (!Open())
                {
                    throw new Exception("Não foi possível conectar ao banco de dados.");
                }

                string queryConsultar = "SELECT * FROM leitor WHERE nome = @nome";
                MySqlCommand cmd = new MySqlCommand(queryConsultar, conectar);
                cmd.Parameters.AddWithValue("@nome", Nome);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    table.Load(reader);
                }
                else
                {
                    MessageBox.Show("Leitor não encontrado.");
                }

                reader.Close();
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



    }
}
