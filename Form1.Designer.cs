
namespace SistemaSupermercado
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtNome = new System.Windows.Forms.TextBox();
            this.txtCategoria = new System.Windows.Forms.TextBox();
            this.txtEstoque = new System.Windows.Forms.TextBox();
            this.txtPreco = new System.Windows.Forms.TextBox();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.btnExcluir = new System.Windows.Forms.Button();
            this.dgvProdutos = new System.Windows.Forms.DataGridView();
            this.cmbProdutos = new System.Windows.Forms.ComboBox();
            this.txtQuantidade = new System.Windows.Forms.TextBox();
            this.btnAdicionar = new System.Windows.Forms.Button();
            this.lstCarrinho = new System.Windows.Forms.ListBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnFinalizar = new System.Windows.Forms.Button();
            this.txtNota = new System.Windows.Forms.TextBox();

            ((System.ComponentModel.ISupportInitialize)(this.dgvProdutos)).BeginInit();
            this.SuspendLayout();

            this.txtNome.Location = new System.Drawing.Point(20, 20);
            this.txtNome.Name = "txtNome";
            this.txtNome.PlaceholderText = "Nome";

            this.txtCategoria.Location = new System.Drawing.Point(20, 50);
            this.txtCategoria.PlaceholderText = "Categoria";

            this.txtEstoque.Location = new System.Drawing.Point(20, 80);
            this.txtEstoque.PlaceholderText = "Estoque";

            this.txtPreco.Location = new System.Drawing.Point(20, 110);
            this.txtPreco.PlaceholderText = "Preço";

            this.btnSalvar.Location = new System.Drawing.Point(20, 150);
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);

            this.btnExcluir.Location = new System.Drawing.Point(120, 150);
            this.btnExcluir.Text = "Excluir";
            this.btnExcluir.Click += new System.EventHandler(this.btnExcluir_Click);

            this.dgvProdutos.Location = new System.Drawing.Point(20, 200);
            this.dgvProdutos.Size = new System.Drawing.Size(500, 150);

            this.cmbProdutos.Location = new System.Drawing.Point(550, 20);
            this.txtQuantidade.Location = new System.Drawing.Point(550, 50);

            this.btnAdicionar.Location = new System.Drawing.Point(550, 80);
            this.btnAdicionar.Text = "Adicionar";
            this.btnAdicionar.Click += new System.EventHandler(this.btnAdicionar_Click);

            this.lstCarrinho.Location = new System.Drawing.Point(550, 120);
            this.lstCarrinho.Size = new System.Drawing.Size(350, 150);

            this.lblTotal.Location = new System.Drawing.Point(550, 280);
            this.lblTotal.Text = "TOTAL: R$ 0";

            this.btnFinalizar.Location = new System.Drawing.Point(550, 320);
            this.btnFinalizar.Text = "Finalizar Compra";
            this.btnFinalizar.Click += new System.EventHandler(this.btnFinalizar_Click);

            this.txtNota.Location = new System.Drawing.Point(550, 360);
            this.txtNota.Multiline = true;
            this.txtNota.Size = new System.Drawing.Size(350, 200);

            this.ClientSize = new System.Drawing.Size(950, 600);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.txtCategoria);
            this.Controls.Add(this.txtEstoque);
            this.Controls.Add(this.txtPreco);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.btnExcluir);
            this.Controls.Add(this.dgvProdutos);
            this.Controls.Add(this.cmbProdutos);
            this.Controls.Add(this.txtQuantidade);
            this.Controls.Add(this.btnAdicionar);
            this.Controls.Add(this.lstCarrinho);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.btnFinalizar);
            this.Controls.Add(this.txtNota);

            this.Text = "Sistema de Supermercado";

            ((System.ComponentModel.ISupportInitialize)(this.dgvProdutos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.TextBox txtCategoria;
        private System.Windows.Forms.TextBox txtEstoque;
        private System.Windows.Forms.TextBox txtPreco;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.DataGridView dgvProdutos;
        private System.Windows.Forms.ComboBox cmbProdutos;
        private System.Windows.Forms.TextBox txtQuantidade;
        private System.Windows.Forms.Button btnAdicionar;
        private System.Windows.Forms.ListBox lstCarrinho;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnFinalizar;
        private System.Windows.Forms.TextBox txtNota;
    }
}
