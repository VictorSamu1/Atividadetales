using System;
using System.Collections.Generic;
using System.Text;
using Modelo;

namespace Persistencia
{
    public class DisciplinaDAL
    {
        public List<Disciplina> Repository { get; set; } = new List<Disciplina>();

        public void Inserir(Disciplina disciplina)
        {
            this.Repository.Add(disciplina);

        }
        public List<Disciplina> ObterTodas()
        {
            return this.Repository;
        }
    }
}

