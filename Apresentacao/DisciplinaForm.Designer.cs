using System;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;

namespace Apresentacao
{
    partial class DisciplinaForm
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
            this.dgvDisciplinas = new System.Windows.Forms.DataGridView();
            this.Nome = new System.Windows.Forms.Label();
            this.CargaHoraria = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.txtCargaHoraria = new System.Windows.Forms.TextBox();
            this.btnGravar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDisciplinas)).BeginInit();
            this.SuspendLayout();

            // dgvDisciplinas
           
            this.dgvDisciplinas.Location = new System.Drawing.Point(60, 160);
            this.dgvDisciplinas.Name = "dgvDisciplinas";
            this.dgvDisciplinas.Size = new System.Drawing.Size(480, 220);
            this.dgvDisciplinas.TabIndex = 5;
            this.dgvDisciplinas.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDisciplinas_CellContentClick);

            
            //Nome
  
            this.Nome.Location = new System.Drawing.Point(60, 30);
            this.Nome.Name = "Nome";
            this.Nome.Size = new System.Drawing.Size(120, 20);
            this.Nome.Text = "Nome da Disciplina:";

            // txtNome
  
            this.txtNome.Location = new System.Drawing.Point(180, 27);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(250, 23);

         
            // CargaHoraria
      
            this.CargaHoraria.Location = new System.Drawing.Point(60, 70);
            this.CargaHoraria.Name = "CargaHoraria";
            this.CargaHoraria.Size = new System.Drawing.Size(100, 20);
            this.CargaHoraria.Text = "Carga Horária:";

           
            // txtCargaHoraria
         
            this.txtCargaHoraria.Location = new System.Drawing.Point(180, 67);
            this.txtCargaHoraria.Name = "txtCargaHoraria";
            this.txtCargaHoraria.Size = new System.Drawing.Size(100, 23);

           
            // btnGravar
        
            this.btnGravar.Location = new System.Drawing.Point(180, 110);
            this.btnGravar.Name = "btnGravar";
            this.btnGravar.Size = new System.Drawing.Size(120, 30);
            this.btnGravar.TabIndex = 4;
            this.btnGravar.Text = "Gravar";
            this.btnGravar.UseVisualStyleBackColor = true;
            this.btnGravar.Click += new System.EventHandler(this.btnGravar_Click);

            
            // DisciplinaForm
           
            this.ClientSize = new System.Drawing.Size(606, 437);
            this.Controls.Add(this.dgvDisciplinas);
            this.Controls.Add(this.Nome);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.CargaHoraria);
            this.Controls.Add(this.txtCargaHoraria);
            this.Controls.Add(this.btnGravar);
            this.Name = "DisciplinaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cadastro de Disciplinas";
            this.Load += new System.EventHandler(this.DisciplinaForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDisciplinas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvDisciplinas;
        private System.Windows.Forms.Label Nome;
        private System.Windows.Forms.Label CargaHoraria;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.TextBox txtCargaHoraria;
        private System.Windows.Forms.Button btnGravar;
      
    }
}