using System;
using System.Collections.Generic;
using System.Text;
using Modelo;
using Persistencia;

namespace Servico
{
    public class DisciplinaServico
    {
        private DisciplinaDAL disciplinaDAL = new DisciplinaDAL();

        public void Inserir(Disciplina disciplina)
        {
            disciplinaDAL.Inserir(disciplina);
        }
        public List<Disciplina> ObterTodas()
        {
            return disciplinaDAL.ObterTodas();
        }

    }
}