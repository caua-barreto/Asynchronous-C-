using System.Diagnostics;

namespace dowloand;

public static class Dowloander
{
    // Simula UM download: espera "ms" milissegundos e devolve um texto
    public static async Task<string> BaixaAsync(string nome, int ms)
    {
        Console.WriteLine($"Iniciando {nome} || {ms}");
        await Task.Delay(ms);
        Console.WriteLine($"Concluido {nome}");
        return $"{nome}: {ms} bytes";
    }

    // Um de cada vez: o tempo total é a SOMA dos tempos
    public static async Task BaixarSeq((string nome, int ms)[] arquivos)
    {
        Console.WriteLine("===Sequencial===");
        var cron = Stopwatch.StartNew();

        foreach (var (nome, ms) in arquivos)
        {
            // o await faz este download terminar antes de começar o próximo
            string resultado = await BaixaAsync(nome, ms);
            Console.WriteLine(resultado);
        }

        cron.Stop();
        Console.WriteLine($"Tempo sequencial: {cron.ElapsedMilliseconds} ms\n");
    }

    // Todos juntos: o tempo total é o do download MAIS DEMORADO
    public static async Task BaixarParalelo((string nome, int ms)[] arquivos)
    {
        Console.WriteLine("===Paralelo===");
        var cron = Stopwatch.StartNew();

        var tarefas = new List<Task<string>>();

        foreach (var (nome, ms) in arquivos)
        {
            // sem await: o download começa e o loop já segue para o próximo
            tarefas.Add(BaixaAsync(nome, ms));
        }

        // agora sim espera todos de uma vez
        string[] resultados = await Task.WhenAll(tarefas);

        foreach (var resultado in resultados)
        {
            Console.WriteLine(resultado);
        }

        cron.Stop();
        Console.WriteLine($"Tempo paralelo: {cron.ElapsedMilliseconds} ms\n");
    }
}
