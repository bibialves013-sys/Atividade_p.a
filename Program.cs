
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividade_de_p.a
{
    class Program {
    static void Main(string[] args)
    {
        Tarefa tarefa1 = new TarefaPessoal(
            "Arrumar o quarto",
            "Casa"
        );

        Tarefa tarefa2 = new TarefaEscolar(
            "Entregar trabalho",
            "História",
            new DateTime(2026, 12, 10)
        );

        Console.WriteLine("Tarefa escolar");
        tarefa1.ExibirDados();

        Console.WriteLine();

        Console.WriteLine("Tarefa escolar");
        tarefa2.ExibirDados();

        tarefa1.MarcarComoConcluida();

        Console.WriteLine();
        Console.WriteLine("Após concluir");

        tarefa1.ExibirDados();
    }
}
}