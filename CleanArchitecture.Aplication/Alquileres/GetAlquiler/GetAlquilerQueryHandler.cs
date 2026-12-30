using CleanArchitecture.Aplication.Abstractions.Data;
using CleanArchitecture.Aplication.Abstractions.Messaging;
using CleanArchitecture.Domain.Abstractions;
using Dapper;

namespace CleanArchitecture.Aplication.Alquileres.GetAlquiler
{
    /// <summary>
    /// Manejador de la consulta que obtiene los datos de un alquiler concreto.
    /// </summary>
    /// <remarks>
    /// Es <c>internal</c> porque los manejadores no deben quedar expuestos fuera de la capa de
    /// aplicación; el resto de capas solo conocen la consulta y su respuesta.
    /// Al ser una consulta (lado de lectura), no pasa por el dominio ni por los repositorios:
    /// lee directamente de la base de datos con Dapper y rellena el DTO
    /// <see cref="AlquilerResponse"/>, sin entidades ni AutoMapper.
    /// </remarks>
    internal sealed class GetAlquilerQueryHandler : IQueryHandler<GetAlquierQuery, AlquilerResponse>
    {
        private readonly ISqlConnectionFactory _sqlConnectionFactory;

        /// <summary>
        /// Crea el manejador con la fábrica de conexiones SQL que utilizará para leer los datos.
        /// </summary>
        /// <param name="sqlConnectionFactory">
        /// Abstracción que crea conexiones a la base de datos, para que la capa de aplicación
        /// no dependa de una implementación concreta de infraestructura.
        /// </param>
        public GetAlquilerQueryHandler(ISqlConnectionFactory sqlConnectionFactory)
        {
            _sqlConnectionFactory = sqlConnectionFactory;
        }

        /// <summary>
        /// Busca un alquiler por su identificador y lo devuelve como <see cref="AlquilerResponse"/>.
        /// </summary>
        public async Task<Result<AlquilerResponse>> Handle(GetAlquierQuery request, CancellationToken cancellationToken)
        {
            using var connection = _sqlConnectionFactory.CreateConnection();

            // Si las consultas se vuelven más avanzadas, se puede mover este SQL
            // a una vista o a un procedimiento almacenado.
            // Cada columna se renombra con un alias para que coincida con el nombre
            // de la propiedad correspondiente de AlquilerResponse.
            var sql = """
                SELECT
                    id AS Id,
                    vehiculo_id AS VehiculoId,
                    user_id AS UserId,
                    status AS Status,
                    precio_por_periodo AS PrecioAlquiler,
                    precio_por_periodo_tipo_moneda AS TipoMonedaAlquiler,
                    precio_mantenimiento AS PrecioMantenimiento,
                    precio_mantenimiento_tipo_moneda AS TipoMonedaMantenimiento,
                    precio_accesorios AS AccesoriosPrecio,
                    precio_accesorios_tipo_moneda AS TipoMonedaAccesorios,
                    precio_total AS PrecioTotal,
                    precio_total_tipo_moneda AS PrecioTotalTipoMoneda,
                    duracion_inicio AS DuracionInicio,
                    duracion_final AS DuracionFinal,
                    fecha_creacion AS FechaCreacion
                FROM alquileres
                WHERE id = @AlquilerId
                """;

            var alquiler = await connection.QueryFirstOrDefaultAsync<AlquilerResponse>(sql, new { request.AlquilerId });

            return alquiler!;
        }

        // ALTERNATIVA HABITUAL EN PROYECTOS REALES (EF Core + proyección directa):
        // En lugar de escribir el SQL a mano con Dapper, muchos equipos hacen la misma lectura con EF Core:
        //
        //   var alquiler = await _context.Alquileres
        //       .AsNoTracking()                       // no vigila cambios: es solo lectura
        //       .Where(a => a.Id == request.AlquilerId)
        //       .Select(a => new AlquilerResponse { /* propiedades */ })
        //       .FirstOrDefaultAsync(cancellationToken);
        //
        // Ventajas: el compilador comprueba nombres de columnas y propiedades, no hay SQL en cadenas
        // y es más fácil de mantener y refactorizar.
        // Inconvenientes: EF añade algo de sobrecarga frente a Dapper, y en consultas complejas
        // (muchos JOIN, agregaciones) puede generar SQL menos óptimo. Aquí se usa Dapper para
        // mostrar que el lado de lectura puede ir por un camino distinto al del dominio.
    }
}