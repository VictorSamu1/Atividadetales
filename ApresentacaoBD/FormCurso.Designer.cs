using System;
using System.Windows.Forms;

namespace Apresentacao
{
    partial class FormCurso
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
            this.dgvCursos = new System.Windows.Forms.DataGridView();
            this.lblID = new System.Windows.Forms.Label();
            this.txtID = new System.Windows.Forms.TextBox();
            this.lblNome = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.lblCargaHoraria = new System.Windows.Forms.Label();
            this.nudCH = new System.Windows.Forms.NumericUpDown();
            this.btnGravar = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvCursos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCH)).BeginInit();
            this.SuspendLayout();

            // 
            // dgvCursos
            // 
            this.dgvCursos.Location = new System.Drawing.Point(60, 160);
            this.dgvCursos.Name = "dgvCursos";
            this.dgvCursos.Size = new System.Drawing.Size(480, 220);
            this.dgvCursos.TabIndex = 5;

            // 
            // lblID
            // 
            this.lblID.Location = new System.Drawing.Point(60, 10);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(120, 20);
            this.lblID.Text = "ID:";

            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(180, 7);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(100, 23);
            this.txtID.Enabled = false; // O ID não é informado pelo usuário

            // 
            // lblNome
            // 
            this.lblNome.Location = new System.Drawing.Point(60, 40);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(120, 20);
            this.lblNome.Text = "Nome:";

            // 
            // txtNome
            // 
            this.txtNome.Location = new System.Drawing.Point(180, 37);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(250, 23);

            // 
            // lblCargaHoraria
            // 
            this.lblCargaHoraria.Location = new System.Drawing.Point(60, 70);
            this.lblCargaHoraria.Name = "lblCargaHoraria";
            this.lblCargaHoraria.Size = new System.Drawing.Size(100, 20);
            this.lblCargaHoraria.Text = "Carga Horária:";

            // 
            // nudCH
            // 
            this.nudCH.Location = new System.Drawing.Point(180, 67);
            this.nudCH.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudCH.Name = "nudCH";
            this.nudCH.Size = new System.Drawing.Size(120, 23);

            // 
            // btnGravar
            // 
            this.btnGravar.Location = new System.Drawing.Point(180, 110);
            this.btnGravar.Name = "btnGravar";
            this.btnGravar.Size = new System.Drawing.Size(120, 30);
            this.btnGravar.TabIndex = 4;
            this.btnGravar.Text = "Gravar";
            this.btnGravar.UseVisualStyleBackColor = true;
            this.btnGravar.Click += new System.EventHandler(this.BtnGravar_Click);

            // 
            // FormCurso
            // 
            this.ClientSize = new System.Drawing.Size(606, 437);
            this.Controls.Add(this.dgvCursos);
            this.Controls.Add(this.lblID);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.lblCargaHoraria);
            this.Controls.Add(this.nudCH);
            this.Controls.Add(this.btnGravar);
            this.Name = "FormCurso";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Disciplinas";

            ((System.ComponentModel.ISupportInitialize)(this.dgvCursos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCH)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvCursos;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label lblCargaHoraria;
        private System.Windows.Forms.NumericUpDown nudCH;
        private System.Windows.Forms.Button btnGravar;
    }
}