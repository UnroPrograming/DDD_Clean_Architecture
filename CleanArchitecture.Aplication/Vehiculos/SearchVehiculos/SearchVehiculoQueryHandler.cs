using CleanArchitecture.Aplication.Abstractions.Data;
using CleanArchitecture.Aplication.Abstractions.Messaging;
using CleanArchitecture.Aplication.Vehiculos.SearchVehiculos.Responses;
using CleanArchitecture.Domain.Abstractions;
using CleanArchitecture.Domain.Alquileres;
using Dapper;

namespace CleanArchitecture.Aplication.Vehiculos.SearchVehiculos
{
    internal sealed class SearchVehiculoQueryHandler : IQueryHandler<SearchVehiculosQuery, IReadOnlyList<VehiculoResponse>>
    {
        private static readonly int[] _activeAlquilerStatuses =
        {
            (int)AlquilerStatus.Reservado,
            (int)AlquilerStatus.Confirmado,
            (int)AlquilerStatus.Completado
        };
        private readonly ISqlConnectionFactory _sqlConnectionFactory;

        public SearchVehiculoQueryHandler(ISqlConnectionFactory sqlConnectionFactory)
        {
            _sqlConnectionFactory = sqlConnectionFactory;
        }

        public async Task<Result<IReadOnlyList<VehiculoResponse>>> Handle(SearchVehiculosQuery request, CancellationToken cancellationToken)
        {
            if(request.fechaInicio > request.fechaFinal)
            {
                return new List<VehiculoResponse>();
            }

            using var connection = _sqlConnectionFactory.CreateConnection();

            const string sql = """
                SELECT
                    v.id AS Id,
                    v.modelo AS Modelo,
                    v.vim AS Vim,
                    v.precio_monto AS Precio,
                    v.precio_tipo_moneda AS TipoMoneda,
                    v.direccion_pais AS Pais,
                    v.direccion_departamento AS Departamento,
                    v.direccion_provincia AS Provincia,
                    v.direccion_ciudad AS Ciudad,
                    v.direccion_calle AS Calle

                FROM vehiculos v
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM alquileres a
                    WHERE a.vehiculo_id = v.id
                      AND a.duracion_inicio <= @fechaFinal
                      AND a.duracion_final >= @fechaInicio
                      AND a.status = ANY(@ActiveAlquilerStatuses)
                )
            """;

            var vehiculos = await connection
                // Indica que la consulta se introducirá dentro de los dos primeros parámetros y que el resultado final se mapeará en VehiculoResponse.
                .QueryAsync<VehiculoResponse, DireccionResponse, VehiculoResponse>
                (
                    sql,
                    (vehiculo, direccion) =>
                    {
                        vehiculo.Direccion = direccion;
                        return vehiculo;
                    },
                    new
                    {
                        StartDate = request.fechaInicio,
                        EndDate = request.fechaFinal,
                        _activeAlquilerStatuses
                    },
                    splitOn: "Pais"
                );

            return vehiculos.ToList();
        }
    }
}
