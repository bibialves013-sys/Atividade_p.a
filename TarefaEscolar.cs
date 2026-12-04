using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividade_de_p.a
{
    public class TarefaEscolar : Tarefa
    {
        public string Materia { get; set; }
        public DateTime DataEntrega { get; set; }

        public TarefaEscolar(string descricao, string materia, DateTime dataEntrega)
            : base(descricao)
        {
            Materia = materia;
            DataEntrega = dataEntrega;
        }

        public override void ExibirDados()
        {
            base.ExibirDados();
            Console.WriteLine($"Matéria: {Materia}");
            Console.WriteLine($"Data de entrega: {DataEntrega.ToString("dd/MM/yyyy")}");
        }
    }
}
