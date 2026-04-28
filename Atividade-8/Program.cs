using Atividade8;

Console.WriteLine("Reserva 1:");
Reserva r1 = new Reserva("", 0, 0, 0, "");
Console.WriteLine();
r1.ExibirReserva();
Console.WriteLine();
r1.CalcularTotal(r1.ValorDiaria + r1.QuantidadeDiarias);
Console.WriteLine();
r1.AdicionarDiarias(0);
Console.WriteLine("Reserva Atualizada");
r1.CalcularTotal(r1.ValorDiaria + r1.QuantidadeDiarias);
Console.WriteLine();
r1.CancelarReserva();
r1.ExibirReserva();
Console.WriteLine();

Console.WriteLine("Reserva 2:");
Reserva r2 = new Reserva("", 0, 0, 0, "");
Console.WriteLine();
r2.ExibirReserva();
Console.WriteLine();
r2.CalcularTotal(r2.ValorDiaria + r2.QuantidadeDiarias);
Console.WriteLine();
r2.AdicionarDiarias(0);
Console.WriteLine("Reserva Atualizada");
r2.CalcularTotal(r2.ValorDiaria + r2.QuantidadeDiarias);
Console.WriteLine();
r2.ExibirReserva();