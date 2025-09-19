using MySql.Data.MySqlClient;
using Org.BouncyCastle.Crmf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Dotme_Atualizado
{
    public partial class frmConsulta : Form
    {
        MySqlConnection Conexao;
        string data_source = "datasource=localhost; username=root; password=; database=db_cadastro";

        public frmConsulta()
        {
            InitializeComponent();

            // Configuração do ListView para exibição dos dados
            lstFuncionario.View = View.Details;
            lstFuncionario.LabelEdit = true;
            lstFuncionario.AllowColumnReorder = true;
            lstFuncionario.FullRowSelect = true;
            lstFuncionario.GridLines = true;

            // Definindo as colunas no ListView
            lstFuncionario.Columns.Add("Codigo", 100, HorizontalAlignment.Left);
            lstFuncionario.Columns.Add("Nome Completo", 200, HorizontalAlignment.Left);
            lstFuncionario.Columns.Add("Genêro", 200, HorizontalAlignment.Left);
            lstFuncionario.Columns.Add("Data de Nascimento", 200, HorizontalAlignment.Left);
            lstFuncionario.Columns.Add("CPF", 200, HorizontalAlignment.Left);
            lstFuncionario.Columns.Add("RG", 200, HorizontalAlignment.Left);
            lstFuncionario.Columns.Add("E-mail", 200, HorizontalAlignment.Left);
            lstFuncionario.Columns.Add("Telefone", 200, HorizontalAlignment.Left);
            lstFuncionario.Columns.Add("UF", 200, HorizontalAlignment.Left);
            lstFuncionario.Columns.Add("Cidade", 200, HorizontalAlignment.Left);
            lstFuncionario.Columns.Add("Bairro", 200, HorizontalAlignment.Left);
            lstFuncionario.Columns.Add("Rua", 200, HorizontalAlignment.Left);
            lstFuncionario.Columns.Add("Número", 200, HorizontalAlignment.Left);
            lstFuncionario.Columns.Add("CEP", 200, HorizontalAlignment.Left);
            lstFuncionario.Columns.Add("Complemento", 200, HorizontalAlignment.Left);

            // Carrega os dados dos clientes na interface
            carregar_funcionario();

            // Adiciona manipuladores de eventos
            lstFuncionario.MouseDoubleClick += lstFuncionario_MouseDoubleClick;
            lstFuncionario.SelectedIndexChanged += lstFuncionario_SelectedIndexChanged;
            btnEditar.Click += btnEditar_Click; // Garante que o evento de clique está associado ao botão

            // Torna os botões de edição e exclusão invisíveis no início
            btnExcluir.Visible = false;
            btnEditar.Visible = false;
        }

        private void carregar_funcionarios_com_query(string query)
        {
            try
            {
                Conexao = new MySqlConnection(data_source);
                Conexao.Open();

                MySqlCommand cmd = new MySqlCommand(query, Conexao);

                if (query.Contains("@q"))
                {
                    cmd.Parameters.AddWithValue("@q", "%" + txtBuscar.Text + "%");
                }

                MySqlDataReader reader = cmd.ExecuteReader();
                lstFuncionario.Items.Clear();

                while (reader.Read())
                {
                    string[] row =
                    {
                        Convert.ToString(reader.GetInt32(0)),
                        reader.GetString(1),
                        reader.GetString(2),
                        reader.IsDBNull(3) ? "" : reader.GetDateTime(3).ToString("dd/MM/yyyy"),
                        reader.GetString(4),
                        reader.GetString(5),
                        reader.GetString(6),
                        reader.GetString(7),
                        reader.GetString(8),
                        reader.GetString(9),
                        reader.GetString(10),
                        reader.GetString(11),
                        reader.GetString(12),
                        reader.GetString(13),
                        reader.GetString(14),
                    };

                    lstFuncionario.Items.Add(new ListViewItem(row));
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Erro {ex.Number} ocorreu: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (Conexao != null && Conexao.State == ConnectionState.Open)
                {
                    Conexao.Close();
                }
            }
        }

        private void carregar_funcionario()
        {
            string query = "SELECT * FROM dadosdofuncionario ORDER BY id DESC";
            carregar_funcionarios_com_query(query);
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            string query = "SELECT * FROM dadosdofuncionario WHERE nome LIKE @q OR cpf LIKE @q ORDER BY id DESC";
            carregar_funcionarios_com_query(query);
        }

        // Método que encapsula a lógica de abrir o formulário de edição
        private void AbrirFormularioEdicao()
        {
            if (lstFuncionario.SelectedItems.Count > 0)
            {
                string idStr = lstFuncionario.SelectedItems[0].SubItems[0].Text;

                if (int.TryParse(idStr, out int id))
                {
                    // Abre o formulário de edição passando o ID
                    frmEditarFuncionario editarForm = new frmEditarFuncionario(id);
                    editarForm.ShowDialog();

                    // Recarrega a lista após o formulário de edição ser fechado
                    carregar_funcionario();
                }
            }
        }

        private void lstFuncionario_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            // O clique duplo agora executa a mesma lógica do botão de edição
            AbrirFormularioEdicao();
        }

        private void lstFuncionario_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Controla a visibilidade dos botões de exclusão e edição
            if (lstFuncionario.SelectedItems.Count > 0)
            {
                btnExcluir.Visible = true;
                btnEditar.Visible = true;
            }
            else
            {
                btnExcluir.Visible = false;
                btnEditar.Visible = false;
            }
        }

        // Método de clique para o botão de edição
        private void btnEditar_Click(object sender, EventArgs e)
        {
            AbrirFormularioEdicao();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (lstFuncionario.SelectedItems.Count > 0)
            {
                string idStr = lstFuncionario.SelectedItems[0].SubItems[0].Text;

                if (int.TryParse(idStr, out int codigo_funcionario))
                {
                    string nome_funcionario = lstFuncionario.SelectedItems[0].SubItems[1].Text;

                    DialogResult opcaoDigitada = MessageBox.Show(
                        $"Tem certeza que deseja excluir o cadastro de {nome_funcionario} (ID: {codigo_funcionario})?",
                        "Confirmação de Exclusão",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (opcaoDigitada == DialogResult.Yes)
                    {
                        try
                        {
                            Conexao = new MySqlConnection(data_source);
                            Conexao.Open();
                            MySqlCommand cmd = new MySqlCommand();
                            cmd.Connection = Conexao;
                            cmd.CommandText = "DELETE FROM dadosdofuncionario WHERE id = @codigo";
                            cmd.Parameters.AddWithValue("@codigo", codigo_funcionario);
                            cmd.ExecuteNonQuery();

                            MessageBox.Show(
                                "O cadastro foi EXCLUÍDO com sucesso!",
                                "SUCESSO",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            carregar_funcionario();
                        }
                        catch (MySqlException ex)
                        {
                            MessageBox.Show($"Erro {ex.Number} ocorreu: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Ocorreu: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        finally
                        {
                            if (Conexao != null && Conexao.State == ConnectionState.Open)
                            {
                                Conexao.Close();
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Não foi possível obter o ID do funcionário para exclusão.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecione um funcionário na lista para excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}