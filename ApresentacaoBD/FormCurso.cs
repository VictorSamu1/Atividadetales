using System;
using System.Windows.Forms;
using ModeloBD;
using ServicoBD;

namespace Apresentacao
{
    public partial class FormCurso : Form
    {
        private CursoServico cursoServico = new CursoServico();

        public FormCurso()
        {
            InitializeComponent();
            RefreshDataGridView();
        }

        private void RefreshDataGridView()
        {
            dgvCursos.DataSource = cursoServico.TodosOsCursos();
        }

        // Método de Refatoração solicitado
        private void LimparControles()
        {
            txtNome.Clear();
            nudCH.Value = 0;
            txtNome.Focus();
        }

        private void BtnGravar_Click(object sender, EventArgs e)
        {
            try
            {
                Curso curso = new Curso()
                {
                    Nome = txtNome.Text,
                    CargaHoraria = (int)nudCH.Value
                };

                cursoServico.Gravar(curso);

                LimparControles();
                RefreshDataGridView();

                MessageBox.Show("Curso gravado com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao gravar: " + ex.Message);
            }
        }
    }
}