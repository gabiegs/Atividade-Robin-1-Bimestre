using Atividade3;
using System.Numerics;

Produto _produto = new Produto();
_produto.ReceberDados();
_produto.AdicionarEstoque(_produto.QuantidadeEstoque);
_produto.RemoverEstoque(_produto.QuantidadeEstoque);
_produto.MostrarProduto();