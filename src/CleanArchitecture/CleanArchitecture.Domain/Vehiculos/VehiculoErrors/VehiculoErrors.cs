using CleanArchitecture.Domain.Abstractions;

namespace CleanArchitecture.Domain.Vehiculos.VehiculoErrors
{
    public static class VehiculoErrors
    {
        public static Error VehiculoNotFound => new(
            "Vehiculo.NotFound",
            "The vehicle does not exist.");


    }
}
