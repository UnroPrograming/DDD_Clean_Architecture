using CleanArchitecture.Aplication.Abstractions.Messaging;

namespace CleanArchitecture.Aplication.Alquileres.ReservarAlquiler
{
    //Normalmente son una clase pero vamos a definirlo como record para utilizar nuevas funcionalidades de C# 9 como la inmutabilidad y la igualdad estructural.
    public record ReservarAlquilerCommand(
        Guid vehiculoId,
        Guid userId,
        DateOnly fechaInicio,
        DateOnly fechaFin

        ) : ICommand<Guid>
    {
    }
}
