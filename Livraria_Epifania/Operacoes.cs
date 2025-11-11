using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Threading.Tasks;

using MySql.Data.MySqlClient;

namespace Livraria_Epifania
{
    internal class Operacoes : Conexao
    {
        public byte PageIndex { get => index; set => index = value; }
        private byte index; 

        /*
         1 = usuario
         2 = compras

         3 = editora
         4 = categorias
         5 = tipo
         6 = livros
         7 = estoque
         8 = preço

         */


        private string[] table = { "Editora", "Livro", "Leitor" };
        private string[] tableDataCreate = { "nome, email, telefone", "isbn, titulo, data, autor, editora, sinopse", "nome, email, data, telefone, endereco" };

        public string? id { get; set; }
        public string? d1 { get; set; }
        public string? d2 { get; set; }
        public string? d3 { get; set; }
        public string? d4 { get; set; }
        public string? d5 { get; set; }
        public string? d6 { get; set; }
        public string? d7 { get; set; }
        public string? d8 { get; set; }
        public string? d9 { get; set; }
        public string? d10 { get; set; }
        public string? d11 { get; set; }
        public string? d12 { get; set; }



        private string getValuesForInsert() // Indica a string query para inserts
        {
            switch (index)
            {
                case 0: return $"'{d1}','{d2}', '{d3}'";
                case 1: return $"'{d1}','{d2}', '{d3}','{d4}',{d5},'{d6}', {d7} ";
                case 2: return $"'{d1}','{d2}', '{d3}','{d4}','{d5}' ";
                default:
                    System.Windows.Forms.MessageBox.Show("Create: erro no index da tabela");
                    return $"0";
            }
        }


        public virtual async Task Insert()
        {
            string query = $"INSERT INTO {table[index]}({tableDataCreate[index]}) VALUES({getValuesForInsert()})";
            if (this.Open() == true)
            {
                MySqlCommand cmd = new MySqlCommand(query, conectar);
                try
                { 
                    if(cmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("Operação realizada com sucesso!");
                    }
                }

                catch(MySqlException ex)
                {
                    switch (ex.Number)
                    {
                        case 1452: System.Windows.Forms.MessageBox.Show($"Erro: {ex.Number}\nChave estrangeira não encontrada"); break;
                        case 1062: System.Windows.Forms.MessageBox.Show($"Erro: {ex.Number}\nValor *único* repetindo"); break;
                        default: System.Windows.Forms.MessageBox.Show($"Erro: {ex.Number}\n{ex.Message}"); break;
                    }
                }
                finally
                {
                this.Close();
                }
            }
        }
        private string getValuesForUpdate() // Indica a string query para updates
        {
            switch (index)
            {
                case 0: return $"nome = '{d1}', email = '{d2}', telefone = '{d3}'";
                case 1: return $"titulo = '{d1}', isbn = {d2}, data = '{d3}', autor = '{d4}', editora = {d5}, sinopse = '{d6}'";
                case 2: return $"nome = '{d1}', email = '{d2}', data = '{d3}', telefone = '{d4}', endereco = '{d5}'";
                default:
                    System.Windows.Forms.MessageBox.Show("Update: erro no index da tabela");
                    return $"0";
            }
        }

        public virtual void Update()
        {
            string query = $"UPDATE {table[index]} SET {getValuesForUpdate()} WHERE id_{table[index]} = {id}";
            if (this.Open() == true)
            {
                MySqlCommand cmd = new MySqlCommand(query, conectar);
                cmd.ExecuteNonQuery();
                this.Close();
            }
        }

        public virtual void Delete()
        {
            string query = $"DELETE FROM {table[index]} WHERE id_{table[index]} = {id}";
            if (this.Open() == true)
            {
                MySqlCommand cmd = new MySqlCommand(query, conectar);
                try
                {
                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("Operação realizada com sucesso!");
                    }
                }
                catch (MySqlException ex)
                {

                    switch (ex.Number)
                    {
                        case 1451: System.Windows.Forms.MessageBox.Show($"Erro: {ex.Number}\nChave estrangeira em restrição não pode ser deletada"); break;
                        default: System.Windows.Forms.MessageBox.Show($"Erro: {ex.Number}\n{ex.Message}"); break;
                    }
                }
                finally {
                    this.Close();
                }
                
            }
        }


        public DataTable Read()
        {
            this.Open();
            string mSQL;

            if (index == 1)
            { //string especial pro livro
                mSQL = $"SELECT l.id_livro, l.isbn, l.titulo, l.data, l.autor, e.nome AS editora, l.sinopse FROM Livro l JOIN Editora e ON l.editora = e.id_editora;";
            }
            else
            {
                mSQL = $"SELECT * from {table[index]}";
            }

                MySqlCommand cmd = new MySqlCommand(mSQL, conectar);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            this.Close();

            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

    }
}
