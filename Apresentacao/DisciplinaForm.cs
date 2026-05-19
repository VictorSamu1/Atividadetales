using Modelo;
using Servico;
using System;
using System.Windows.Forms;

namespace Apresentacao
{
    public partial class DisciplinaForm : Form
    {
        DisciplinaServico disciplinaServico = new DisciplinaServico();

        public DisciplinaForm()
        {
            InitializeComponent();
        }

        // Função corrigida com o nome exato esperado pelo Designer
        private void btnGravar_Click(object sender, EventArgs e)
        {
            try
            {
                disciplinaServico.Inserir(new Disciplina()
                {
                    Nome = txtNome.Text,
                    CargaHoraria = Convert.ToInt16(txtCargaHoraria.Text)
                });

                AtualizarDataGridView();
                MessageBox.Show("Inserção realizada com sucesso!");

                txtNome.Clear();
                txtCargaHoraria.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao guardar: " + ex.Message);
            }
        }

        private void AtualizarDataGridView()
        {
            dgvDisciplinas.DataSource = null;
            dgvDisciplinas.DataSource = disciplinaServico.ObterTodas();
        }

        private void dgvDisciplinas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void DisciplinaForm_Load(object sender, EventArgs e)
        {
            AtualizarDataGridView();
        }

    }
}