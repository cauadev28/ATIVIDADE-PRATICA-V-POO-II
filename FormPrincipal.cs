using System;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;
using Estacionamento.Models;
using Estacionamento.Repositories;
using Estacionamento.Enums;

namespace Estacionamento
{
    public class FormPrincipal : Form
    {
        private readonly VeiculoRepository _veiculoRepo = new VeiculoRepository();
        private readonly TicketRepository _ticketRepo = new TicketRepository();
        
        private Ticket _ticketSaidaAtivo = null;

        // Elementos do Layout
        private TabControl tabControl;
        
        // Elementos da Aba Entrada
        private TabPage tabEntrada;
        private TextBox txtEntradaPlaca;
        private TextBox txtEntradaModelo;
        private TextBox txtEntradaCor;
        private ComboBox cbEntradaTipo;
        private TextBox txtEntradaVaga;
        private CheckBox chkSimularRetroativo;
        private NumericUpDown numMinutosRetroativos;
        private Button btnConfirmarEntrada;

        // Elementos da Aba Saída
        private TabPage tabSaida;
        private TextBox txtSaidaPlacaBusca;
        private Button btnBuscarTicket;
        private Label lblSaidaVeiculoInfo;
        private Label lblSaidaEntradaInfo;
        private Label lblSaidaTempoInfo;
        private Label lblSaidaValorInfo;
        private ComboBox cbSaidaFormaPagamento;
        private TextBox txtSaidaValorPago;
        private Label lblSaidaTroco;
        private Button btnFinalizarPagamento;
        private GroupBox gbResumo;
        private GroupBox gbPagamento;

        // Elementos da Aba Estacionados
        private TabPage tabEstacionados;
        private DataGridView dgvEstacionados;
        private Button btnAtualizarEstacionados;

        // Elementos da Aba Cadastrados
        private TabPage tabCadastrados;
        private DataGridView dgvCadastrados;
        private Button btnAtualizarCadastrados;

        public FormPrincipal()
        {
            InitializeComponent();
            CarregarDadosIniciais();
        }

        private void InitializeComponent()
        {
            this.Text = "Sistema de Gestão de Estacionamento";
            this.Size = new Size(880, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Tab Control
            tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;
            this.Controls.Add(tabControl);

            // Tab 1: Registrar Entrada
            tabEntrada = new TabPage("Registrar Entrada");
            InicializarTabEntrada();
            tabControl.TabPages.Add(tabEntrada);

            // Tab 2: Registrar Saída e Pagamento
            tabSaida = new TabPage("Registrar Saída / Pagamento");
            InicializarTabSaida();
            tabControl.TabPages.Add(tabSaida);

            // Tab 3: Veículos Estacionados
            tabEstacionados = new TabPage("Veículos Estacionados");
            InicializarTabEstacionados();
            tabControl.TabPages.Add(tabEstacionados);

            // Tab 4: Veículos Cadastrados
            tabCadastrados = new TabPage("Todos os Veículos");
            InicializarTabCadastrados();
            tabControl.TabPages.Add(tabCadastrados);

            // Evento ao trocar de aba
            tabControl.SelectedIndexChanged += TabControl_SelectedIndexChanged;
        }

        private void InicializarTabEntrada()
        {
            var gb = new GroupBox();
            gb.Text = "Cadastro de Entrada de Veículo";
            gb.Size = new Size(820, 500);
            gb.Location = new Point(20, 20);
            tabEntrada.Controls.Add(gb);

            var lblPlaca = new Label { Text = "Placa (ex: ABC-1234):", Location = new Point(30, 40), Size = new Size(150, 20) };
            txtEntradaPlaca = new TextBox { Location = new Point(190, 37), Size = new Size(180, 20), CharacterCasing = CharacterCasing.Upper };
            txtEntradaPlaca.Leave += TxtEntradaPlaca_Leave;

            var lblModelo = new Label { Text = "Modelo:", Location = new Point(30, 80), Size = new Size(150, 20) };
            txtEntradaModelo = new TextBox { Location = new Point(190, 77), Size = new Size(250, 20) };

            var lblCor = new Label { Text = "Cor:", Location = new Point(30, 120), Size = new Size(150, 20) };
            txtEntradaCor = new TextBox { Location = new Point(190, 117), Size = new Size(180, 20) };

            var lblTipo = new Label { Text = "Tipo de Veículo:", Location = new Point(30, 160), Size = new Size(150, 20) };
            cbEntradaTipo = new ComboBox { Location = new Point(190, 157), Size = new Size(180, 20), DropDownStyle = ComboBoxStyle.DropDownList };
            cbEntradaTipo.Items.Add("Moto (R$ 5/h)");
            cbEntradaTipo.Items.Add("Carro (R$ 10/h)");
            cbEntradaTipo.Items.Add("Caminhão (R$ 18/h + taxa de carga)");
            cbEntradaTipo.SelectedIndex = 1; // Padrão Carro

            var lblVaga = new Label { Text = "Vaga (ex: A-01):", Location = new Point(30, 200), Size = new Size(150, 20) };
            txtEntradaVaga = new TextBox { Location = new Point(190, 197), Size = new Size(120, 20) };

            chkSimularRetroativo = new CheckBox { Text = "Simular entrada retroativa para testes?", Location = new Point(30, 250), Size = new Size(300, 20) };
            chkSimularRetroativo.CheckedChanged += (s, e) => numMinutosRetroativos.Enabled = chkSimularRetroativo.Checked;

            var lblMinutos = new Label { Text = "Minutos atrás:", Location = new Point(50, 285), Size = new Size(100, 20) };
            numMinutosRetroativos = new NumericUpDown { Location = new Point(190, 282), Size = new Size(100, 20), Minimum = 1, Maximum = 9999, Enabled = false };

            btnConfirmarEntrada = new Button { Text = "Confirmar Entrada", Location = new Point(190, 340), Size = new Size(180, 40), BackColor = Color.LightGreen };
            btnConfirmarEntrada.Click += BtnConfirmarEntrada_Click;

            gb.Controls.AddRange(new Control[] {
                lblPlaca, txtEntradaPlaca,
                lblModelo, txtEntradaModelo,
                lblCor, txtEntradaCor,
                lblTipo, cbEntradaTipo,
                lblVaga, txtEntradaVaga,
                chkSimularRetroativo,
                lblMinutos, numMinutosRetroativos,
                btnConfirmarEntrada
            });
        }

        private void InicializarTabSaida()
        {
            var gbBusca = new GroupBox { Text = "Buscar Veículo Estacionado", Location = new Point(20, 20), Size = new Size(820, 80) };
            var lblPlacaBusca = new Label { Text = "Placa do Veículo:", Location = new Point(30, 35), Size = new Size(120, 20) };
            txtSaidaPlacaBusca = new TextBox { Location = new Point(160, 32), Size = new Size(180, 20), CharacterCasing = CharacterCasing.Upper };
            btnBuscarTicket = new Button { Text = "Buscar Ticket", Location = new Point(360, 30), Size = new Size(120, 25) };
            btnBuscarTicket.Click += BtnBuscarTicket_Click;
            gbBusca.Controls.AddRange(new Control[] { lblPlacaBusca, txtSaidaPlacaBusca, btnBuscarTicket });
            tabSaida.Controls.Add(gbBusca);

            gbResumo = new GroupBox { Text = "Resumo da Permanência", Location = new Point(20, 110), Size = new Size(400, 390), Enabled = false };
            lblSaidaVeiculoInfo = new Label { Text = "Veículo: -", Location = new Point(20, 40), Size = new Size(360, 40), Font = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold) };
            lblSaidaEntradaInfo = new Label { Text = "Horário Entrada: -", Location = new Point(20, 100), Size = new Size(360, 20) };
            lblSaidaTempoInfo = new Label { Text = "Tempo de Permanência: -", Location = new Point(20, 140), Size = new Size(360, 20) };
            lblSaidaValorInfo = new Label { Text = "VALOR TOTAL: R$ 0,00", Location = new Point(20, 200), Size = new Size(360, 40), Font = new Font(FontFamily.GenericSansSerif, 14, FontStyle.Bold), ForeColor = Color.DarkBlue };
            gbResumo.Controls.AddRange(new Control[] { lblSaidaVeiculoInfo, lblSaidaEntradaInfo, lblSaidaTempoInfo, lblSaidaValorInfo });
            tabSaida.Controls.Add(gbResumo);

            gbPagamento = new GroupBox { Text = "Realizar Pagamento", Location = new Point(440, 110), Size = new Size(400, 390), Enabled = false };
            var lblForma = new Label { Text = "Forma de Pagamento:", Location = new Point(20, 40), Size = new Size(150, 20) };
            cbSaidaFormaPagamento = new ComboBox { Location = new Point(180, 37), Size = new Size(180, 20), DropDownStyle = ComboBoxStyle.DropDownList };
            cbSaidaFormaPagamento.Items.Add("Dinheiro");
            cbSaidaFormaPagamento.Items.Add("Cartão");
            cbSaidaFormaPagamento.SelectedIndex = 0;
            cbSaidaFormaPagamento.SelectedIndexChanged += CbSaidaFormaPagamento_SelectedIndexChanged;

            var lblValorPago = new Label { Text = "Valor Pago (Dinheiro):", Location = new Point(20, 90), Size = new Size(150, 20) };
            txtSaidaValorPago = new TextBox { Location = new Point(180, 87), Size = new Size(120, 20) };
            txtSaidaValorPago.TextChanged += TxtSaidaValorPago_TextChanged;

            lblSaidaTroco = new Label { Text = "Troco: R$ 0,00", Location = new Point(20, 140), Size = new Size(360, 20), Font = new Font(FontFamily.GenericSansSerif, 11, FontStyle.Bold), ForeColor = Color.DarkGreen };

            btnFinalizarPagamento = new Button { Text = "Finalizar Saída", Location = new Point(110, 220), Size = new Size(180, 45), BackColor = Color.LightBlue };
            btnFinalizarPagamento.Click += BtnFinalizarPagamento_Click;

            gbPagamento.Controls.AddRange(new Control[] { lblForma, cbSaidaFormaPagamento, lblValorPago, txtSaidaValorPago, lblSaidaTroco, btnFinalizarPagamento });
            tabSaida.Controls.Add(gbPagamento);
        }

        private void InicializarTabEstacionados()
        {
            dgvEstacionados = new DataGridView
            {
                Location = new Point(20, 20),
                Size = new Size(820, 440),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            tabEstacionados.Controls.Add(dgvEstacionados);

            btnAtualizarEstacionados = new Button { Text = "Atualizar Lista", Location = new Point(20, 480), Size = new Size(150, 35) };
            btnAtualizarEstacionados.Click += (s, e) => CarregarEstacionados();
            tabEstacionados.Controls.Add(btnAtualizarEstacionados);
        }

        private void InicializarTabCadastrados()
        {
            dgvCadastrados = new DataGridView
            {
                Location = new Point(20, 20),
                Size = new Size(820, 440),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            tabCadastrados.Controls.Add(dgvCadastrados);

            btnAtualizarCadastrados = new Button { Text = "Atualizar Lista", Location = new Point(20, 480), Size = new Size(150, 35) };
            btnAtualizarCadastrados.Click += (s, e) => CarregarCadastrados();
            tabCadastrados.Controls.Add(btnAtualizarCadastrados);
        }

        private void CarregarDadosIniciais()
        {
            CarregarEstacionados();
            CarregarCadastrados();
        }

        private void TabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl.SelectedTab == tabEstacionados)
            {
                CarregarEstacionados();
            }
            else if (tabControl.SelectedTab == tabCadastrados)
            {
                CarregarCadastrados();
            }
        }

        private void CarregarEstacionados()
        {
            try
            {
                var tickets = _ticketRepo.ListarAbertos();
                var bindingList = new List<object>();
                foreach (var t in tickets)
                {
                    bindingList.Add(new
                    {
                        Id = t.Id,
                        Placa = t.PlacaVeiculo,
                        Modelo = t.Veiculo?.Modelo ?? "Desconhecido",
                        Cor = t.Veiculo?.Cor ?? "-",
                        Tipo = t.Veiculo?.Tipo.ToString() ?? "-",
                        Vaga = t.Vaga,
                        DataEntrada = t.DataEntrada.ToString("dd/MM/yyyy HH:mm:ss")
                    });
                }
                dgvEstacionados.DataSource = null;
                dgvEstacionados.DataSource = bindingList;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar veículos estacionados: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CarregarCadastrados()
        {
            try
            {
                var veiculos = _veiculoRepo.ListarTodos();
                var bindingList = new List<object>();
                foreach (var v in veiculos)
                {
                    bindingList.Add(new
                    {
                        Placa = v.Placa,
                        Modelo = v.Modelo,
                        Cor = v.Cor,
                        Tipo = v.Tipo.ToString(),
                        ValorHora = v.ValorHora.ToString("C"),
                        TaxaAdicional = v.TaxaAdicional.ToString("C")
                    });
                }
                dgvCadastrados.DataSource = null;
                dgvCadastrados.DataSource = bindingList;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar lista de veículos: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtEntradaPlaca_Leave(object sender, EventArgs e)
        {
            string placa = txtEntradaPlaca.Text.Trim();
            if (string.IsNullOrEmpty(placa)) return;

            try
            {
                var veiculo = _veiculoRepo.ObterPorPlaca(placa);
                if (veiculo != null)
                {
                    txtEntradaModelo.Text = veiculo.Modelo;
                    txtEntradaCor.Text = veiculo.Cor;
                    cbEntradaTipo.SelectedIndex = (int)veiculo.Tipo;
                    
                    txtEntradaModelo.Enabled = false;
                    txtEntradaCor.Enabled = false;
                    cbEntradaTipo.Enabled = false;
                }
                else
                {
                    txtEntradaModelo.Text = "";
                    txtEntradaCor.Text = "";
                    txtEntradaModelo.Enabled = true;
                    txtEntradaCor.Enabled = true;
                    cbEntradaTipo.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar dados do veículo: " + ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnConfirmarEntrada_Click(object sender, EventArgs e)
        {
            try
            {
                string placa = txtEntradaPlaca.Text.ToUpper().Trim();
                string modelo = txtEntradaModelo.Text.Trim();
                string cor = txtEntradaCor.Text.Trim();
                string vaga = txtEntradaVaga.Text.Trim();

                if (string.IsNullOrEmpty(placa) || string.IsNullOrEmpty(vaga))
                {
                    MessageBox.Show("Placa e Vaga são campos obrigatórios!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var ticketExistente = _ticketRepo.ObterAbertoPorPlaca(placa);
                if (ticketExistente != null)
                {
                    MessageBox.Show($"Este veículo já possui um ticket em aberto na vaga '{ticketExistente.Vaga}'!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Veiculo veiculo = _veiculoRepo.ObterPorPlaca(placa);
                if (veiculo == null)
                {
                    if (string.IsNullOrEmpty(modelo) || string.IsNullOrEmpty(cor))
                    {
                        MessageBox.Show("Para veículos novos, Modelo e Cor são obrigatórios!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    TipoVeiculo tipo = (TipoVeiculo)cbEntradaTipo.SelectedIndex;
                    switch (tipo)
                    {
                        case TipoVeiculo.Moto:
                            veiculo = new Moto(placa, modelo, cor);
                            break;
                        case TipoVeiculo.Carro:
                            veiculo = new Carro(placa, modelo, cor);
                            break;
                        case TipoVeiculo.Caminhao:
                            veiculo = new Caminhao(placa, modelo, cor);
                            break;
                    }
                }

                var ticket = new Ticket(placa, vaga)
                {
                    Veiculo = veiculo
                };

                if (chkSimularRetroativo.Checked)
                {
                    int minutos = (int)numMinutosRetroativos.Value;
                    ticket.DataEntrada = DateTime.Now.AddMinutes(-minutos);
                }

                _ticketRepo.RegistrarEntrada(ticket);

                MessageBox.Show($"Entrada registrada com sucesso! Ticket #{ticket.Id} na Vaga {ticket.Vaga}", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtEntradaPlaca.Text = "";
                txtEntradaModelo.Text = "";
                txtEntradaCor.Text = "";
                txtEntradaVaga.Text = "";
                txtEntradaModelo.Enabled = true;
                txtEntradaCor.Enabled = true;
                cbEntradaTipo.Enabled = true;
                chkSimularRetroativo.Checked = false;
                numMinutosRetroativos.Value = 1;

                CarregarEstacionados();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao registrar entrada: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnBuscarTicket_Click(object sender, EventArgs e)
        {
            try
            {
                string placa = txtSaidaPlacaBusca.Text.ToUpper().Trim();
                if (string.IsNullOrEmpty(placa))
                {
                    MessageBox.Show("Digite uma placa para buscar!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var ticket = _ticketRepo.ObterAbertoPorPlaca(placa);
                if (ticket == null)
                {
                    MessageBox.Show("Nenhum ticket ativo encontrado para esta placa.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ResetarCamposSaida();
                    return;
                }

                _ticketSaidaAtivo = ticket;
                _ticketSaidaAtivo.DataSaida = DateTime.Now;

                TimeSpan diff = _ticketSaidaAtivo.DataSaida.Value - _ticketSaidaAtivo.DataEntrada;
                double minutos = diff.TotalMinutes;
                if (minutos < 0) minutos = 0;

                decimal valor = _ticketSaidaAtivo.Veiculo.CalcularValor(minutos);
                _ticketSaidaAtivo.ValorTotal = valor;

                lblSaidaVeiculoInfo.Text = $"Veículo: {_ticketSaidaAtivo.Veiculo.Modelo} ({_ticketSaidaAtivo.Veiculo.Cor}) - Tipo: {_ticketSaidaAtivo.Veiculo.Tipo}";
                lblSaidaEntradaInfo.Text = $"Entrada: {_ticketSaidaAtivo.DataEntrada:dd/MM/yyyy HH:mm:ss} \nSaída: {_ticketSaidaAtivo.DataSaida:dd/MM/yyyy HH:mm:ss}";
                lblSaidaTempoInfo.Text = $"Permanência: {(int)minutos} minutos ({(int)minutos / 60}h e {(int)minutos % 60}min)";
                lblSaidaValorInfo.Text = $"VALOR TOTAL: {valor:C}";

                gbResumo.Enabled = true;
                gbPagamento.Enabled = true;

                if (valor == 0)
                {
                    cbSaidaFormaPagamento.Enabled = false;
                    txtSaidaValorPago.Enabled = false;
                    txtSaidaValorPago.Text = "0,00";
                    lblSaidaTroco.Text = "Livre de tarifa (tolerância)";
                }
                else
                {
                    cbSaidaFormaPagamento.Enabled = true;
                    cbSaidaFormaPagamento.SelectedIndex = 0; // Dinheiro
                    txtSaidaValorPago.Enabled = true;
                    txtSaidaValorPago.Text = "";
                    lblSaidaTroco.Text = "Troco: R$ 0,00";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar ticket: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CbSaidaFormaPagamento_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSaidaFormaPagamento.SelectedIndex == 1) // Cartão
            {
                txtSaidaValorPago.Enabled = false;
                if (_ticketSaidaAtivo != null)
                {
                    txtSaidaValorPago.Text = _ticketSaidaAtivo.ValorTotal.Value.ToString("F2");
                }
                lblSaidaTroco.Text = "Troco: R$ 0,00";
            }
            else // Dinheiro
            {
                txtSaidaValorPago.Enabled = true;
                txtSaidaValorPago.Text = "";
                lblSaidaTroco.Text = "Troco: R$ 0,00";
            }
        }

        private void TxtSaidaValorPago_TextChanged(object sender, EventArgs e)
        {
            CalcularTroco();
        }

        private void CalcularTroco()
        {
            if (_ticketSaidaAtivo == null || _ticketSaidaAtivo.ValorTotal == null) return;
            if (cbSaidaFormaPagamento.SelectedIndex == 1) return; // Cartão

            decimal valorTotal = _ticketSaidaAtivo.ValorTotal.Value;
            if (decimal.TryParse(txtSaidaValorPago.Text, out decimal pago))
            {
                if (pago >= valorTotal)
                {
                    decimal troco = pago - valorTotal;
                    lblSaidaTroco.Text = $"Troco: {troco:C}";
                    lblSaidaTroco.ForeColor = Color.DarkGreen;
                }
                else
                {
                    lblSaidaTroco.Text = "Valor pago insuficiente";
                    lblSaidaTroco.ForeColor = Color.Red;
                }
            }
            else
            {
                lblSaidaTroco.Text = "Troco: R$ 0,00";
                lblSaidaTroco.ForeColor = Color.Black;
            }
        }

        private void BtnFinalizarPagamento_Click(object sender, EventArgs e)
        {
            if (_ticketSaidaAtivo == null) return;

            try
            {
                decimal valorTotal = _ticketSaidaAtivo.ValorTotal.Value;
                TipoPagamento tipoPagamento = (TipoPagamento)cbSaidaFormaPagamento.SelectedIndex;

                if (valorTotal > 0 && tipoPagamento == TipoPagamento.Dinheiro)
                {
                    if (!decimal.TryParse(txtSaidaValorPago.Text, out decimal pago) || pago < valorTotal)
                    {
                        MessageBox.Show("O valor pago em dinheiro é inválido ou insuficiente!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                if (valorTotal > 0)
                {
                    var pagamento = new Pagamento(_ticketSaidaAtivo.Id, tipoPagamento, valorTotal);
                    _ticketRepo.RegistrarPagamento(pagamento);
                }

                _ticketSaidaAtivo.Status = "Pago";
                _ticketRepo.RegistrarSaida(_ticketSaidaAtivo);

                MessageBox.Show("Pagamento concluído e veículo liberado!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetarCamposSaida();
                txtSaidaPlacaBusca.Text = "";
                CarregarEstacionados();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao concluir pagamento: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetarCamposSaida()
        {
            _ticketSaidaAtivo = null;
            lblSaidaVeiculoInfo.Text = "Veículo: -";
            lblSaidaEntradaInfo.Text = "Horário Entrada: -";
            lblSaidaTempoInfo.Text = "Tempo de Permanência: -";
            lblSaidaValorInfo.Text = "VALOR TOTAL: R$ 0,00";
            txtSaidaValorPago.Text = "";
            lblSaidaTroco.Text = "Troco: R$ 0,00";
            gbResumo.Enabled = false;
            gbPagamento.Enabled = false;
        }
    }
}
