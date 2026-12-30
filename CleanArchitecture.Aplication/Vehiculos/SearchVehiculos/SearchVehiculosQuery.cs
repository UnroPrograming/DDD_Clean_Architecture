using CleanArchitecture.Aplication.Abstractions.Messaging;
using CleanArchitecture.Aplication.Vehiculos.SearchVehiculos.Responses;

namespace CleanArchitecture.Aplication.Vehiculos.SearchVehiculos
{
    public record SearchVehiculosQuery(
        DateOnly fechaInicio,
        DateOnly fechaFinal
    ) : IQuery<List<IReadOnlyList<VehiculoResponse>>>;
}
