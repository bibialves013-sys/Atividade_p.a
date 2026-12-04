using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividade_de_p.a
{
    public class TarefaPessoal : Tarefa
    {
        public string Categoria { get; set; }

        public TarefaPessoal (string descricao, string categoria) : base(descricao)
        {
            Categoria = categoria;
        }

        public override void ExibirDados()
        {
            base.ExibirDados();
            Console.WriteLine($"Categoria: {Categoria}");
        }
    }
}

