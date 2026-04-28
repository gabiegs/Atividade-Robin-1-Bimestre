using Atividade5;

Hospede hospede = new Hospede();
hospede.ReceberDados();
Console.WriteLine("Dseja atualizar o telefone?\n1 = Sim - - 2 = Não");
if (int.Parse(Console.ReadLine()) == 1)
{
    Console.WriteLine("Digite o novo telefone:");
    hospede.AtualizarTelefone(hospede.telefone);
    hospede.MostrarDados();
}
else
{
    Console.WriteLine("Telefone não atualizado.");
    hospede.MostrarDados();
}

Reserva reserva = new Reserva();
reserva.ReceberDados();
reserva.CalcularTotal(reserva.ValorTotal);

Console.WriteLine("Deseja aplicar um desconto?\n1 = Sim - - 2 = Não");
if (int.Parse(Console.ReadLine()) == 1)
{
    reserva.AplicarDesconto(reserva.ValorTotal);
    reserva.MostrarReserva();
}
else
{
    Console.WriteLine("Desconto não aplicado.\n");
    reserva.MostrarReserva();
}