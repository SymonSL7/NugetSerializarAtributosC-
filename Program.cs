
using Newtonsoft.Json;
using NugetSerializarAtributosC_.Models;

Console.Clear();

DateTime dataAtual = DateTime.Now;

List<Venda> listaVendas = new List<Venda>();

Venda v1 = new Venda(id: 1, nome:"P1", preco: 10.5M, dataVenda: dataAtual);
Venda v2 = new Venda(id: 2, nome: "P2", preco: 50M, dataVenda: dataAtual);
Venda v3 = new Venda(id: 3, nome: "P3", preco: 99.99M, dataVenda: dataAtual);
Venda v4 = new Venda(id: 4, nome: "P4", preco: 259.80M, dataVenda: dataAtual);

listaVendas.Add(v1);
listaVendas.Add(v2);
listaVendas.Add(v3);
listaVendas.Add(v4);

string serializado = JsonConvert.SerializeObject(listaVendas, Formatting.Indented);

File.WriteAllText("Arquivos/vendas.json", serializado);

//-----------------------------------------Deserializando----------------------------------------------------------

string conteudoArquivo = File.ReadAllText("Arquivos/vendas.json");

List<Vendas> vendasLista = JsonConvert.DeserializeObject<List<Vendas>>(conteudoArquivo);

foreach (Vendas vendasList in vendasLista)
{

    Console.WriteLine($"Id: {vendasList.Id}, Produto: {vendasList.Produto}, Preço {vendasList.Preco}, " +
    $"Data: {vendasList.DataVenda.ToString("dd/MM/yyyy HH:mm")}");

}