using System.Globalization;
using System.Runtime.InteropServices;
using ExemploExplorando.Models;
using Newtonsoft.Json;

Pessoa p1 = new Pessoa(nome: "Maycon", sobrenome: "Rodrigues");
Pessoa p2 = new Pessoa(nome: "Marcos", sobrenome: "Silva");

//Listas
Curso cursoingles = new Curso();
cursoingles.Nome = "Ingles";
cursoingles.Alunos = new List<Pessoa>();

cursoingles.AdicionarAluno(p1);
cursoingles.AdicionarAluno(p2);
cursoingles.ListarAlunos();

//datas
string dataString = "2022-04-17 18:00";
DateTime.TryParseExact(dataString, "yyyy-MM-dd HH:mm",
                      CultureInfo.InstalledUICulture,
                      DateTimeStyles.None, out DateTime data);
Console.WriteLine(data);

//tratamento de exceções e leitura de arquivos
try
{
  string[] linhas = File.ReadAllLines("Arquivos/arquivoLeitura.txt");
  foreach (string linha in linhas)
  {
    Console.WriteLine(linha);
  }
}
catch (FileNotFoundException ex)
{
  Console.WriteLine($"Arquivo nao encontrado, exceção {ex.Message}");
}
catch (DirectoryNotFoundException ex)
{
  Console.WriteLine($"Directorio nao encontrado, exceção {ex.Message}");
}
catch (Exception ex)
{
  Console.WriteLine($"Ocorreu um erro generico, exceção {ex.Message}");
}
finally
{
  Console.WriteLine($"Executou ate aqui");
}
//Serialização

List<Venda> listaVendas = new List<Venda>();
Venda v1 = new Venda(1, "Material de escritorio", 25M, DateTime.Parse("20-09-2025"));
Venda v2 = new Venda(2, "licenca de software ", 110M, DateTime.Parse("20-10-2024"));

listaVendas.Add(v1);
listaVendas.Add(v2);
string serializado = JsonConvert.SerializeObject(listaVendas, Formatting.Indented);
Console.WriteLine(serializado);
try
{
  File.WriteAllText("Arquivos/vendas.json", serializado);
}
catch (Exception ex)
{
  Console.WriteLine($"Ocorreu um erro inesperado, {ex.Message}");
}

string conteudoArquivo = File.ReadAllText("Arquivos/vendas.json");
List<Venda> listaVenda = JsonConvert.DeserializeObject<List<Venda>>(conteudoArquivo);
foreach (Venda venda in listaVenda)
{
  Console.WriteLine($"Id: {venda.Id}, Produto: {venda.Produto}," +
                    $"Preco: {venda.Preco} Data: {venda.Datavenda.ToString("dd/MM/yyyy HH:MM")} ");
}