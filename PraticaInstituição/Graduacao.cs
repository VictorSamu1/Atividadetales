using System;
using System.Collections.Generic;
using System.Text;

namespace PraticaInstituição
{
    class Graduacao : Curso
    {
        public int Semestres { get; set; }


        public override void RegistarDisciplina(Disciplina d)
        {
            if (Disciplinas.Count < 24)
                Disciplinas.Add(d);
        }
    }
}