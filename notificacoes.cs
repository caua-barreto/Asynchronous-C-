namespace notificacao;

public interface ICanalNotificacao
{
    string Nome {get;}

    Task<bool> Enviar_msg(string pessoa, string mensagem);

}

public abstract class CanalNotificacao:ICanalNotificacao
{

    public abstract string Nome { get;}

    protected abstract int Tempo_ms();

    public async Task<bool> Enviar_msg(string pessoa, string mensagem)
    {

        Console.WriteLine($"{Nome} || Iniciando envio para a {pessoa}");
        await Task.Delay(Tempo_ms());
        Console.WriteLine($"{Nome} || Enviada: {mensagem}");
        return true;


    }

}

public class Email:CanalNotificacao
{
    Random rng = new Random();
    public override string Nome => "Email";

    protected override int Tempo_ms() => rng.Next(400, 800);
}

public class Sms:CanalNotificacao
{

    Random rng = new Random();
    public override string Nome => "SMS";

    protected override int Tempo_ms() => rng.Next(100, 400);
}

public class PushCanal:CanalNotificacao
{

    Random rng = new Random();
    public override string Nome => "Push";

    protected override int Tempo_ms() => rng.Next(300, 600);
}



// Serviço que orquestra o envio: não sabe COMO cada canal envia,
// só conhece o contrato ICanalNotificacao (pode receber qualquer canal novo).
public class ServicoNotificacao
{
    private readonly List<ICanalNotificacao> _canais;

    public ServicoNotificacao(IEnumerable<ICanalNotificacao> canais)
    {
        _canais = canais.ToList();
    }

    // dicionário: chave = pessoa, valor = mensagem
    // Retorna quantos envios deram certo.
    public async Task<int> NotificarTodos(Dictionary<string, string> mensagens)
    {
        var tarefas = new List<Task<bool>>();

        // 1) DISPARA tudo, sem await: cada chamada já começa a rodar
        foreach (var (pessoa, mensagem) in mensagens)
        {
            foreach (var canal in _canais)
            {
                tarefas.Add(canal.Enviar_msg(pessoa, mensagem));
            }
        }

        // 2) ESPERA todas juntas: o tempo total é o do envio mais lento
        bool[] resultados = await Task.WhenAll(tarefas);

        return resultados.Count(ok => ok);
    }
}