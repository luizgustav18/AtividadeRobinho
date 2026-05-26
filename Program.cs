using System;

class Ingresso
{
    public string NomeCliente { get; set; }
    public string Filme { get; set; }
    public int NumeroPoltrona { get; set; }
    public double Valor { get; set; }
    public bool MeiaEntrada { get; set; }
}

class Program
{
    static void Main()
    {
        List<Ingresso> ingressos = new List<Ingresso>();

        int op = 0;

        while (op != 3)
        {
            Console.WriteLine("\n=== CINEMA ===");
            Console.WriteLine("1 - Cadastrar ingresso");
            Console.WriteLine("2 - Listar ingressos vendidos");
            Console.WriteLine("3 - Sair");

            Console.Write("Escolha uma opção: ");
            op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1:

                    Ingresso novoIngresso = new Ingresso();

                    Console.Write("Nome do cliente: ");
                    novoIngresso.NomeCliente = Console.ReadLine();

                    Console.Write("Nome do filme: ");
                    novoIngresso.Filme = Console.ReadLine();

                    Console.Write("Número da poltrona: ");
                    novoIngresso.NumeroPoltrona = int.Parse(Console.ReadLine());

                    bool poltronaOcupada = ingressos.Any(i =>
                        i.Filme.ToLower() == novoIngresso.Filme.ToLower() &&
                        i.NumeroPoltrona == novoIngresso.NumeroPoltrona);

                    if (poltronaOcupada)
                    {
                        Console.WriteLine("Essa poltrona já foi vendida para esse filme!");
                        break;
                    }

                    Console.Write("Valor do ingresso: ");
                    novoIngresso.Valor = double.Parse(Console.ReadLine());

                    Console.Write("É meia entrada? (sim/não): ");
                    string resposta = Console.ReadLine().ToLower();

                    novoIngresso.MeiaEntrada = resposta == "sim";

                    ingressos.Add(novoIngresso);

                    Console.WriteLine("Ingresso cadastrado com sucesso!");
                    break;

                case 2:

                    if (ingressos.Count == 0)
                    {
                        Console.WriteLine("Nenhum ingresso vendido.");
                    }
                    else
                    {
                        foreach (Ingresso ingresso in ingressos)
                        {
                            Console.WriteLine("\nCliente: " + ingresso.NomeCliente);
                            Console.WriteLine("Filme: " + ingresso.Filme);
                            Console.WriteLine("Poltrona: " + ingresso.NumeroPoltrona);
                            Console.WriteLine("Valor: R$ " + ingresso.Valor.ToString("F2"));
                            Console.WriteLine("Tipo: " + (ingresso.MeiaEntrada ? "Meia Entrada" : "Inteira"));
                        }
                    }

                    break;

                case 3:
                    Console.WriteLine("Sistema encerrado.");
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        }
    }
}