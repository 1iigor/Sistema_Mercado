
using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SistemaSupermercado
{
    public partial class Form1 : Form
    {
        decimal total = 0;

        public Form1()
        {
            InitializeComponent();
            ListarProdutos();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = Database.GetConnection();

            try
            {
                conn.Open();

                string sql = "INSERT INTO produtos(nome,categoria,estoque,preco,dataCadastro) " +
                             "VALUES(@nome,@categoria,@estoque,@preco,@data)";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@nome", txtNome.Text);
                cmd.Parameters.AddWithValue("@categoria", txtCategoria.Text);
                cmd.Parameters.AddWithValue("@estoque", txtEstoque.Text);
                cmd.Parameters.AddWithValue("@preco", txtPreco.Text);
                cmd.Parameters.AddWithValue("@data", DateTime.Now);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Produto cadastrado!");
                ListarProdutos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void ListarProdutos()
        {
            MySqlConnection conn = Database.GetConnection();

            try
            {
                conn.Open();

                string sql = "SELECT * FROM produtos";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvProdutos.DataSource = dt;

                cmbProdutos.DataSource = dt;
                cmbProdutos.DisplayMember = "nome";
                cmbProdutos.ValueMember = "preco";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dgvProdutos.CurrentRow == null)
                return;

            int id = Convert.ToInt32(dgvProdutos.CurrentRow.Cells["id"].Value);

            MySqlConnection conn = Database.GetConnection();

            try
            {
                conn.Open();

                string sql = "DELETE FROM produtos WHERE id=@id";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Produto excluído!");
                ListarProdutos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            string produto = cmbProdutos.Text;
            int qtd = Convert.ToInt32(txtQuantidade.Text);
            decimal preco = Convert.ToDecimal(cmbProdutos.SelectedValue);

            decimal subtotal = qtd * preco;
            total += subtotal;

            lstCarrinho.Items.Add(
                produto + " | Qtd: " + qtd +
                " | Unitário: R$ " + preco +
                " | Subtotal: R$ " + subtotal
            );

            lblTotal.Text = "TOTAL: R$ " + total;
        }

        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            txtNota.Clear();

            txtNota.AppendText("SUPERMERCADO BRAGA\r\n");
            txtNota.AppendText("Data: " + DateTime.Now + "\r\n");
            txtNota.AppendText("-----------------------------------\r\n");

            foreach (var item in lstCarrinho.Items)
            {
                txtNota.AppendText(item.ToString() + "\r\n");
            }

            txtNota.AppendText("-----------------------------------\r\n");
            txtNota.AppendText("TOTAL DA COMPRA: R$ " + total);

            MessageBox.Show("Compra finalizada!");
        }
    }
}
