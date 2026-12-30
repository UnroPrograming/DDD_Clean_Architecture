using CleanArchitecture.Aplication.Abstractions.Data;
using CleanArchitecture.Aplication.Abstractions.Messaging;
using CleanArchitecture.Aplication.Vehiculos.SearchVehiculos.Responses;
using CleanArchitecture.Domain.Abstractions;
using CleanArchitecture.Domain.Alquileres;
using Dapper;

namespace CleanArchitecture.Aplication.Vehiculos.SearchVehiculos
{
    /// <summary>
    /// Manejador de la consulta que busca los vehículos disponibles en un rango de fechas.
    /// </summary>
    /// <remarks>
    /// Un vehículo se considera disponible si no tiene ningún alquiler activo (reservado,
    /// confirmado o completado) que se solape con el rango pedido.
    /// Es <c>internal</c> porque los manejadores no deben quedar expuestos fuera de la capa de
    /// aplicación. Al ser una consulta (lado de lectura), no pasa por el dominio ni por los
    /// repositorios: lee directamente de la base de datos con Dapper y rellena los DTO
    /// <see cref="VehiculoResponse"/> y <see cref="DireccionResponse"/>, sin entidades ni AutoMapper.
    /// </remarks>
    internal sealed class SearchVehiculoQueryHandler : IQueryHandler<SearchVehiculosQuery, IReadOnlyList<VehiculoResponse>>
    {
        /// <summary>
        /// Estados de alquiler que ocupan un vehículo y, por tanto, impiden que esté disponible.
        /// </summary>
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

        /// <summary>
        /// Devuelve los vehículos que no tienen alquileres activos solapados con el rango de fechas.
        /// </summary>
        public async Task<Result<IReadOnlyList<VehiculoResponse>>> Handle(SearchVehiculosQuery request, CancellationToken cancellationToken)
        {
            // Rango de fechas inválido: no se consulta la BBDD y se devuelve una lista vacía.
            if (request.fechaInicio > request.fechaFinal)
            {
                return new List<VehiculoResponse>();
            }

            using var connection = _sqlConnectionFactory.CreateConnection();

            // Se seleccionan los vehículos para los que NO EXISTE un alquiler activo que se solape
            // con el rango (empieza antes de que acabe el rango y termina después de que empiece).
            // Las columnas de la dirección van al final para poder separarlas con "splitOn".
            const string sql = """
                SELECT
                    v.id AS Id,
                    v.modelo AS Modelo,
                    v.vin AS Vin,
                    v.precio_monto AS Precio,
                    v.precio_tipo_moneda AS TipoMoneda,
                    v.direccion_pais AS Pais,
                    v.direccion_provincia AS Provincia,
                    v.direccion_ciudad AS Ciudad,
                    v.direccion_calle AS Calle,
                    v.direccion_piso AS Piso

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
                // Multi-mapping de Dapper: cada fila del SELECT se divide en dos objetos.
                // Las columnas anteriores a "Pais" rellenan VehiculoResponse y, desde "Pais"
                // hasta el final, DireccionResponse. La función recibe ambos objetos y los une
                // (la dirección se asigna al vehículo); el resultado final es VehiculoResponse.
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
                       fechaInicio = request.fechaInicio,
                       fechaFinal = request.fechaFinal,
                       ActiveAlquilerStatuses = _activeAlquilerStatuses
                   },
                    splitOn: "Pais"
                );

            return vehiculos.ToList();
        }

        // ALTERNATIVA HABITUAL EN PROYECTOS REALES (EF Core + proyección directa):
        // En lugar de escribir el SQL a mano con Dapper, muchos equipos hacen la misma lectura con EF Core:
        //
        //   var vehiculos = await _context.Vehiculos
        //       .AsNoTracking()                       // no vigila cambios: es solo lectura
        //       .Where(v => !_context.Alquileres.Any(a =>
        //           a.VehiculoId == v.Id
        //           && a.Duracion.FechaInicio <= request.fechaFinal
        //           && a.Duracion.FechaFin >= request.fechaInicio
        //           && _activeAlquilerStatuses.Contains((int)a.Status)))
        //       .Select(v => new VehiculoResponse { /* propiedades y Direccion */ })
        //       .ToListAsync(cancellationToken);
        //
        // Ventajas: el compilador comprueba nombres de propiedades, no hay SQL en cadenas y no
        // necesitas multi-mapping ni "splitOn": la dirección se proyecta como un objeto anidado.
        // Inconvenientes: EF añade algo de sobrecarga frente a Dapper y, en consultas complejas,
        // puede generar SQL menos óptimo. Aquí se usa Dapper para mostrar que el lado de lectura
        // puede ir por un camino distinto al del dominio.
    }
}