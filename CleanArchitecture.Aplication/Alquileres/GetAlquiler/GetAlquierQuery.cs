using CleanArchitecture.Aplication.Abstractions.Messaging;

namespace CleanArchitecture.Aplication.Alquileres.GetAlquiler
{
    public sealed record GetAlquierQuery(Guid AlquilerId) : IQuery<AlquilerResponse>
    {
    }
}
