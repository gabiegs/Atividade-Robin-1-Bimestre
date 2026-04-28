using Atividade_4;

CalculadoraDeSalario calculadora = new CalculadoraDeSalario();

calculadora.ReceberDados();
calculadora.CalcularAumento(calculadora.SalarioFinal);
calculadora.CalcularDesconto(calculadora.SalarioFinal);
calculadora.MostrarSalario();