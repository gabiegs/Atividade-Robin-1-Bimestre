using Atividade_6;
using Atividade6;
using System;
using System.Collections.Generic;
using System.Text;

namespace Atividade6
{
    internal class Pedido : Produto
    {
        public int NumeroPedido { get; private set; }
        public string Cliente { get; set; }
        public string Vendedor { get; set; }
        public string Produto { get; set; }
        public double Pagamento { get; set; }
        public string Entrega { get; set; }

        public void CalcularValorFinal()
        {

        }
    }
}