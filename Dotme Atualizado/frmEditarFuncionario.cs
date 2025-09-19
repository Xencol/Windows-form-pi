using MySql.Data.MySqlClient;
using Org.BouncyCastle.Crmf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dotme_Atualizado
{
    public partial class frmEditarFuncionario : Form
    {
        //Conexão com o bancos de dados MySql
        MySqlConnection Conexao;
        string data_source = "datasource=localhost; username=root; password=; database=db_cadastro";

        private int? codigo_funcionario = null;

        public frmEditarFuncionario()
        {
            InitializeComponent();
            
        }

        public frmEditarFuncionario(int id)
        {
            InitializeComponent();
            codigo_funcionario = id;
            CarregarFuncionarioPorId(id);
        }


        private void CarregarFuncionarioPorId(int id)
{
    string query = "SELECT * FROM dadosdofuncionario WHERE id = @id";

    try
    {
        Conexao = new MySqlConnection(data_source);
        Conexao.Open();

        MySqlCommand cmd = new MySqlCommand(query, Conexao);
        cmd.Parameters.AddWithValue("@id", id);

        MySqlDataReader reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            txtNome.Text = reader["nome"].ToString();
            txtGenero.Text = reader["genero"].ToString();
            txtDtnasc.Text = Convert.ToDateTime(reader["dtnasc"]).ToString("dd/MM/yyyy");
            txtCPF.Text = reader["cpf"].ToString();
            txtRG.Text = reader["rg"].ToString();
            txtEmail.Text = reader["email"].ToString();
            txtTelefone.Text = reader["telefone"].ToString();
            txtUF.Text = reader["uf"].ToString();
            txtCidade.Text = reader["cidade"].ToString();
            txtBairro.Text = reader["bairro"].ToString();
            txtRua.Text = reader["rua"].ToString();
            txtNumero.Text = reader["numero"].ToString();
            txtCEP.Text = reader["cep"].ToString();
            txtComplemento.Text = reader["complemento"].ToString();
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show("Erro ao carregar dados: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
    finally
    {
        if (Conexao != null && Conexao.State == ConnectionState.Open)
            Conexao.Close();
    }
}


        private void carregar_funcioanrio_com_query(string query)

        {

            try

            {

                //Cria a conexao com o banco de dados

                Conexao = new MySqlConnection(data_source);

                Conexao.Open();

                //Executa a consulta SQL fornecida

                MySqlCommand cmd = new MySqlCommand(query, Conexao);

              
                //Execute o comando e obtem os resultados

                MySqlDataReader reader = cmd.ExecuteReader();
               


                //Preenche o listview com od dados do cliente

                while (reader.Read())

                {

                    //Cria uma linha para cada cliente com os dados retornados da consulta

                    string[] row =

                      {

                Convert.ToString(reader.GetInt32(0)),    

                reader.GetString(1),                     
                reader.GetString(2),                                
                reader.GetString(3),                    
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

                  
                }

            }

            catch (MySqlException ex)

            {

                //Trata erros relacionados ao MYSQL

                MessageBox.Show("Erro " + ex.Number + " ocorreu: " + ex.Message,

                                "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            catch (Exception ex)

            {

                //Trata outros tipos de erro

                MessageBox.Show("Ocorreu: " + ex.Message,

                                "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            finally

            {

                //Garante que a conexão com o banco será fechada

                if (Conexao != null && Conexao.State == ConnectionState.Open)

                {

                    Conexao.Close();

                }

            }

        }

       
        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try

            {

                //Validação de campos obrigatorios

                if (string.IsNullOrEmpty(txtNome.Text.Trim()) ||
                  string.IsNullOrEmpty(txtGenero.Text.Trim()) ||
                  string.IsNullOrEmpty(txtDtnasc.Text.Trim()) ||
                  string.IsNullOrEmpty(txtCPF.Text.Trim()) ||
                  string.IsNullOrEmpty(txtRG.Text.Trim()) ||
                  string.IsNullOrEmpty(txtEmail.Text.Trim()) ||
                  string.IsNullOrEmpty(txtTelefone.Text.Trim()) ||
                  string.IsNullOrEmpty(txtUF.Text.Trim()) ||
                  string.IsNullOrEmpty(txtCidade.Text.Trim()) ||
                  string.IsNullOrEmpty(txtBairro.Text.Trim()) ||
                  string.IsNullOrEmpty(txtRua.Text.Trim()) ||
                  string.IsNullOrEmpty(txtNumero.Text.Trim()) ||
                  string.IsNullOrEmpty(txtCEP.Text.Trim()))                 

                {

                    MessageBox.Show("Todos os campos devem ser preenchidos.", "Validação",

                        MessageBoxButtons.OK,

                         MessageBoxIcon.Warning);

                    return; //impede o prosseguimento se algum campo estiver vazio

                }

                //Validação do CPF

                string cpf = txtCPF.Text.Trim();

                if (!IsValidCPF(cpf))

                {

                    MessageBox.Show("CPF inválido. Certifique-se de que o CPF tenha 11 dígistos númericos. ",

                        "Validação",

                        MessageBoxButtons.OK,

                        MessageBoxIcon.Warning);

                    return; //Impede o prosseguimento se o CPF for inválido

                }

                string rg = txtRG.Text.Trim();

                if (!IsValidRG(rg))
                {
                    MessageBox.Show("RG inválido. Verifique se está digitado corretamente.",
                        "Validação",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Validação do E-mail
                string email = txtEmail.Text.Trim();

                if (!IsValidEmail(email))
                {
                    MessageBox.Show("E-mail inválido. Certifique-se de incluir o caractere 'ex: teste@teste.com'.",
                        "Validação",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                //Validação do CEP
                string cep = txtCEP.Text.Trim();

                if (!isValidCEPLength(cep))
                {
                    MessageBox.Show("CEP inválido. Certifique-se de que o CEP tenha 8 dígitos numéricos.",
                        "Validação",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                //Cria a conexão com o banco de dados

                Conexao = new MySqlConnection(data_source);

                Conexao.Open();

                //Comando SQL para inserir um novo cliente no banco de dados

                MySqlCommand cmd = new MySqlCommand

                {

                    Connection = Conexao

                };

                cmd.Prepare();

                if (codigo_funcionario == null)

                {

                    //Insert

                    cmd.CommandText = "INSERT INTO dadosdofuncionario(nome, genero, dtnasc, cpf, rg, email, telefone, uf, cidade, bairro, rua, numero, cep, complemento)" +
                   "VALUE(@nome, @genero, @dtnasc, @cpf, @rg, @email, @telefone, @uf, @cidade, @bairro, @rua, @numero, @cep, @complemento)";

                    //Adiciona os parâmetros com os dados do dormulário
                    cmd.Parameters.AddWithValue("@nome", txtNome.Text.Trim());
                    cmd.Parameters.AddWithValue("@genero", txtGenero.Text.Trim());
                    DateTime dataNascimento;
                    if (!DateTime.TryParse(txtDtnasc.Text.Trim(), out dataNascimento))
                    {
                        MessageBox.Show("Data de nascimento inválida. Use o formato DD/MM/AAAA.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    cmd.Parameters.AddWithValue("@dtnasc", dataNascimento);
                    cmd.Parameters.AddWithValue("@cpf", cpf);
                    cmd.Parameters.AddWithValue("@rg", rg);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@telefone", txtTelefone.Text.Trim());
                    cmd.Parameters.AddWithValue("@uf", txtUF.Text.Trim());
                    cmd.Parameters.AddWithValue("@cidade", txtCidade.Text.Trim());
                    cmd.Parameters.AddWithValue("@bairro", txtBairro.Text.Trim());
                    cmd.Parameters.AddWithValue("@rua", txtRua.Text.Trim());
                    cmd.Parameters.AddWithValue("@numero", txtNumero.Text.Trim());
                    cmd.Parameters.AddWithValue("@cep", cep);
                    cmd.Parameters.AddWithValue("@complemento", txtComplemento.Text.Trim());

                    cmd.ExecuteNonQuery();

                    //Mensagem de sucesso

                    MessageBox.Show("Contato inserido com Sucesso: ",

                        "Sucesso",

                        MessageBoxButtons.OK,

                        MessageBoxIcon.Information);

                }

                else

                {

                    //Update

                    cmd.CommandText = $"UPDATE `dadosdofuncionario` SET " +

                         $"nome = @nome," +
                         $"genero = @genero," +
                         $"dtnasc = @dtnasc," +
                         $"cpf = @cpf, " +
                         $"rg = @rg, " +
                         $"email = @email, " +
                         $"telefone = @telefone, " +
                         $"uf = @uf, " +
                         $"cidade = @cidade, " +
                         $"bairro = @bairro, " +
                         $"rua = @rua, " +
                         $"numero = @numero, " +
                         $"cep = @cep, " +
                         $"complemento = @complemento " +
                         

                         $"WHERE id = @codigo";

                    //Adiciona os parâmetros com os dados do formulário

                    cmd.Parameters.AddWithValue("@nome", txtNome.Text.Trim());
                    cmd.Parameters.AddWithValue("@genero", txtGenero.Text.Trim());
                    DateTime dataNascimento;
                    if (!DateTime.TryParse(txtDtnasc.Text.Trim(), out dataNascimento))
                    {
                        MessageBox.Show("Data de nascimento inválida. Use o formato DD/MM/AAAA.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    cmd.Parameters.AddWithValue("@dtnasc", dataNascimento);
                    cmd.Parameters.AddWithValue("@cpf", cpf);
                    cmd.Parameters.AddWithValue("@rg", rg);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@telefone", txtTelefone.Text.Trim());
                    cmd.Parameters.AddWithValue("@uf", txtUF.Text.Trim());
                    cmd.Parameters.AddWithValue("@cidade", txtCidade.Text.Trim());
                    cmd.Parameters.AddWithValue("@bairro", txtBairro.Text.Trim());
                    cmd.Parameters.AddWithValue("@rua", txtRua.Text.Trim());
                    cmd.Parameters.AddWithValue("@numero", txtNumero.Text.Trim());
                    cmd.Parameters.AddWithValue("@cep", cep);
                    cmd.Parameters.AddWithValue("@complemento", txtComplemento.Text.Trim());

                    cmd.Parameters.AddWithValue("@codigo", codigo_funcionario);

                    //Executa o comando de alteração no banco

                    cmd.ExecuteNonQuery();

                    //Mensagem de sucesso

                    MessageBox.Show($"Os dados com o codigo {codigo_funcionario} foram alterados com sucesso!",

                        "Sucesso",

                        MessageBoxButtons.OK,

                        MessageBoxIcon.Information);

                }

                codigo_funcionario = null;

                //Limpa os campos apos o sucesso

                txtNome.Text = String.Empty;
                txtGenero.Text = " ";
                txtDtnasc.Text = " ";
                txtCPF.Text = " ";
                txtRG.Text = " ";
                txtEmail.Text = " ";
                txtTelefone.Text = " ";
                txtUF.Text = " ";
                txtCidade.Text = " ";
                txtBairro.Text = " ";
                txtRua.Text = " ";
                txtNumero.Text = " ";
                txtCEP.Text = " ";
                txtComplemento.Text = " ";
                             
             }

            catch (MySqlException ex)

            {

                //Trata erros relacionados ao MYSQL

                MessageBox.Show("Erro " + ex.Number + " ocorreu: " + ex.Message,

                                "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            catch (Exception ex)

            {

                //Trata outros tipos de erro

                MessageBox.Show("Ocorreu: " + ex.Message,

                                "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            finally

            {

                //Garante que a conexão com o banco será fechada

                if (Conexao != null && Conexao.State == ConnectionState.Open)

                {

                    Conexao.Close();

                }

                this.Close();

            }

        }

        //Função para validar o comprimento do formato do CPF
        private bool IsValidCPF(string cpf)
        {
            cpf = new string(cpf.Where(char.IsDigit).ToArray());

            if (cpf.Length != 11)
                return false;

            // Verifica se todos os dígitos são iguais
            if (cpf.Distinct().Count() == 1)
                return false;

            int[] multiplicador1 = { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] multiplicador2 = { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

            string tempCpf = cpf.Substring(0, 9);
            int soma = 0;

            for (int i = 0; i < 9; i++)
                soma += int.Parse(tempCpf[i].ToString()) * multiplicador1[i];

            int resto = soma % 11;
            int digito1 = resto < 2 ? 0 : 11 - resto;

            tempCpf += digito1;
            soma = 0;

            for (int i = 0; i < 10; i++)
                soma += int.Parse(tempCpf[i].ToString()) * multiplicador2[i];

            resto = soma % 11;
            int digito2 = resto < 2 ? 0 : 11 - resto;

            return cpf.EndsWith(digito1.ToString() + digito2.ToString());
        }

        //Função para validar o comprimento do formato do RG
        private bool IsValidRG(string rg)
        {
            if (string.IsNullOrWhiteSpace(rg))
                return false;

            // Remove tudo que não seja número ou letra X
            rg = rg.ToUpper().Trim();
            rg = new string(rg.Where(c => char.IsDigit(c) || c == 'X').ToArray());

            // Verifica se o RG tem entre 7 e 9 caracteres (alguns estados usam menos)
            if (rg.Length < 7 || rg.Length > 9)
                return false;

            // Verifica se todos os caracteres são iguais (ex: "111111111")
            if (rg.Distinct().Count() == 1)
                return false;

            return true;
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            // Regex básica para e-mail: algo@algo.com ou algo@algo.com.br
            string pattern = @"^[^@\s]+@[^@\s]+\.(com|com\.br)$";
            return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
        }


        //Função para validar o comprimento do formato do CEP
        private bool isValidCEPLength(string cep)
        {
            //Remove todos os caracteres não numéricos
            cep = new string(cep.Where(char.IsDigit).ToArray());

            //Verificar se o CEP tem examente 11 dígitos
            return cep.Length == 8;
        }

        private async Task BuscarEnderecoPorCEP(string cep)
        {
            // Limpa os campos antes de buscar
            txtRua.Text = "";
            txtBairro.Text = "";
            txtCidade.Text = "";
            txtUF.Text = "";

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    // Remove caracteres não numéricos do CEP
                    cep = new string(cep.Where(char.IsDigit).ToArray());

                    if (cep.Length != 8)
                    {
                        MessageBox.Show("CEP inválido. Deve conter 8 dígitos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string url = $"https://viacep.com.br/ws/{cep}/json/";

                    HttpResponseMessage response = await client.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonResult = await response.Content.ReadAsStringAsync();

                        // Verifica se retornou erro
                        if (jsonResult.Contains("\"erro\": true"))
                        {
                            MessageBox.Show("CEP não encontrado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Desserializa JSON
                        var endereco = JsonSerializer.Deserialize<ViaCepResponse>(jsonResult);

                        // Preenche os campos
                        txtRua.Text = endereco.logradouro;
                        txtBairro.Text = endereco.bairro;
                        txtCidade.Text = endereco.localidade;
                        txtUF.Text = endereco.uf;
                    }
                    else
                    {
                        MessageBox.Show("Erro ao consultar o CEP.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao consultar CEP: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Classe para desserializar o JSON do ViaCEP
        public class ViaCepResponse
        {
            public string cep { get; set; }
            public string logradouro { get; set; }
            public string complemento { get; set; }
            public string bairro { get; set; }
            public string localidade { get; set; }
            public string uf { get; set; }
            public string ibge { get; set; }
            public string gia { get; set; }
            public string ddd { get; set; }
            public string siafi { get; set; }
        }
        private async void txtCEP_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtCEP.Text))
            {
                await BuscarEnderecoPorCEP(txtCEP.Text);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
    }

