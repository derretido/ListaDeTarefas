using System;
using System.Collections.Generic;

public class Tarefa
{
    public string Descricao { get; set; }
    public bool Concluida { get; set; }

    public Tarefa(string descricao)
    {
        Descricao = descricao;
        Concluida = false;
    }

    public override string ToString()
    {
        return $"Descrição: {Descricao}, Concluída: {Concluida}";
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        List<Tarefa> tarefas = new List<Tarefa>();

        Console.WriteLine("Quantas tarefas deseja criar?");
        int qtd = int.Parse(Console.ReadLine());

        // Cadastro das tarefas em loop
        for (int i = 0; i < qtd; i++)
        {
            Console.WriteLine($"Digite a descrição da tarefa {i + 1}:");
            string descricao = Console.ReadLine();
            tarefas.Add(new Tarefa(descricao));
        }

        Console.WriteLine("\nLista de tarefas cadastradas:");
        for (int i = 0; i < tarefas.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {tarefas[i]}");
        }

        // Perguntar se cada tarefa está concluída
        for (int i = 0; i < tarefas.Count; i++)
        {
            Console.WriteLine($"\nA tarefa {i + 1} está concluída? Digite 1 para SIM ou 2 para NÃO:");
            string resposta = Console.ReadLine();

            if (resposta == "1")
            {
                tarefas[i].Concluida = true;
            }
            else
            {
                tarefas[i].Concluida = false;
            }
        }

        Console.WriteLine("\nStatus final das tarefas:");
        for (int i = 0; i < tarefas.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {tarefas[i]}");
        }
        Console.WriteLine("\nFim do programa.");
    }
}
