using Atividade7;
using static System.Net.WebRequestMethods;

Filme filme1 = new Filme("", "", 0, 0);

filme1.ExibirResumo();
filme1.EPermitido(filme1.ClassificacaoIndicativa);
filme1.AlterarDuracao(filme1.DuracaoEmMin);
Console.WriteLine();
Filme filme2 = new Filme("", "", 0, 0);

filme2.ExibirResumo();
filme2.EPermitido(filme2.ClassificacaoIndicativa);
filme2.AlterarDuracao(filme2.DuracaoEmMin);