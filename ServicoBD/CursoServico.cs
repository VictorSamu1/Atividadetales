using System.Collections.Generic;
using ModeloBD;
using PersistenciaBD;

namespace ServicoBD
{
    public class CursoServico
    {
        private CursoDAL cursoDAL = new CursoDAL();

        public IList<Curso> TodosOsCursos()
        {
            return cursoDAL.TodosOsCursos();
        }

        public void Gravar(Curso curso)
        {
            cursoDAL.Gravar(curso);
        }
    }
}