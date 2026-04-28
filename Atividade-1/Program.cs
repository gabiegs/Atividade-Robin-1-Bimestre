using ConsoleApp3;

Aluno _aluno = new Aluno();
_aluno.ReceberDados(_aluno.RA, _aluno.Nome, _aluno.NotaProva, _aluno.NotaTrabalho);
_aluno.CalcularMedia(_aluno.NotaFinal);
_aluno.CalcularNotaFinal(_aluno.NotaFinal);
_aluno.ImprimirNotaFinal();