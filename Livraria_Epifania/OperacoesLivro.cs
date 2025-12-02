using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Threading.Tasks;

using MySql.Data.MySqlClient;

namespace Livraria_Epifania
{
    internal class OperacoesLivro : Conexao
    {
        public String Id { get; set; } // opcional, para atualização
        public string? Titulo { get; set; }
        public string? Isbn { get; set; }
        public string? Data { get; set; }
        public string? Autor { get; set; }
        public string? Sinopse { get; set; }
        public int? Editora { get; set; }
        public string? Categoria { get; set; }
        public int? Tipo { get; set; }
        public string? Preco { get; set; }
        public string? Estoque { get; set; }

        public void insert_Livro()
        {
            try
            {
                
                if (!Open()) return;

                string queryInsertLivro = @"INSERT INTO livro (titulo, isbn, data, autor, sinopse,estoque,editora,preco) 
                                    VALUES (@titulo, @isbn, @data, @autor, @sinopse, @estoque, @editora, @preco);
                                    SELECT LAST_INSERT_ID();";

                MySqlCommand cmd = new MySqlCommand(queryInsertLivro, conectar);
                cmd.Parameters.AddWithValue("@titulo", Titulo);
                cmd.Parameters.AddWithValue("@isbn", Isbn);
                cmd.Parameters.AddWithValue("@data", Data);
                cmd.Parameters.AddWithValue("@autor", Autor);
                cmd.Parameters.AddWithValue("@sinopse", Sinopse);
                cmd.Parameters.AddWithValue("@estoque", Estoque);
                cmd.Parameters.AddWithValue("@preco", Preco);
                cmd.Parameters.AddWithValue("@editora", Editora); // id da editora

                int novoIdLivro = Convert.ToInt32(cmd.ExecuteScalar());

                foreach (int idCategoria in (Categoria))
                {
                    string queryCategoria = "INSERT INTO livro_categoria (id_livro, id_categoria) VALUES (@idLivro, @idCategoria)";
                    MySqlCommand cmdCategoria = new MySqlCommand(queryCategoria, conectar);
                    cmdCategoria.Parameters.AddWithValue("@idLivro", novoIdLivro);
                    cmdCategoria.Parameters.AddWithValue("@idCategoria", idCategoria);
                    cmdCategoria.ExecuteNonQuery();
                }

                MessageBox.Show("Livro inserido com sucesso!");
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
      
        public void Deletar_Livro()
        {
            try
            {
                if (!Open()) return;
                string queryDeleteLivro = "DELETE FROM livro WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(queryDeleteLivro, conectar);
                cmd.Parameters.AddWithValue("@id", Id);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Livro deletado com sucesso!");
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
            Titulo = string.Empty;
            Isbn = string.Empty;
            Data = string.Empty;
            Autor = string.Empty;
            Sinopse = string.Empty;
            Editora = 0;
            Categoria = string.Empty;
            Tipo = 0;
            Preco = string.Empty;
            Estoque = string.Empty;
        }


        public DataTable Consultar_Livro()
        {
            DataTable table = new DataTable();

            try
            {
                if (!Open())
                {
                    throw new Exception("Não foi possível conectar ao banco de dados.");
                }

                string queryConsultar = "SELECT * FROM livro WHERE id_livro = @id or isbn like @isbn or titulo like @titulo ";
                MySqlCommand cmd = new MySqlCommand(queryConsultar, conectar);
                cmd.Parameters.AddWithValue("@id", Id);
                cmd.Parameters.AddWithValue("@isbn", "%" + Isbn + "%");
                cmd.Parameters.AddWithValue("@titulo", "%" + Titulo + "%");

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    table.Load(reader);
                }
                else
                {
                    MessageBox.Show("Livro não encontrado.");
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
