using System.Diagnostics;
using dowloand;
using notificacao;

var servico = new ServicoNotificacao(new ICanalNotificacao[]
{
    new Email(),
    new Sms(),
    new PushCanal()
});

var mensagens = new Dictionary<string, string>
{
    ["Ana"]   = "Seu pedido foi enviado",
    ["Bruno"] = "Sua fatura venceu",
    ["Carla"] = "Bem-vinda ao sistema"
};

var relogio = Stopwatch.StartNew();

int enviados = await servico.NotificarTodos(mensagens);

relogio.Stop();
Console.WriteLine($"\n{enviados} notificações enviadas em {relogio.ElapsedMilliseconds} ms\n");

// ===== Downloads =====
var arquivos = new (string nome, int ms)[]
{
    ("a.zip", 1200),
    ("b.zip", 800),
    ("c.zip", 2000),
    ("d.zip", 400),
    ("e.zip", 1000)
};

await Dowloander.BaixarSeq(arquivos);
await Dowloander.BaixarParalelo(arquivos);
