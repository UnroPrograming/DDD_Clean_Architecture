using CleanArchitecture.Domain.Abstractions;
using MediatR;

namespace CleanArchitecture.Aplication.Abstractions.Messaging
{
    /// <summary>
    /// Define el manejador que obtiene la respuesta de una consulta de la aplicación.
    /// </summary>
    /// <typeparam name="TQuery">Tipo de consulta que procesa este manejador.</typeparam>
    /// <typeparam name="TResponse">Tipo de datos que devuelve la consulta.</typeparam>
    /// <remarks>
    /// A diferencia de un manejador de órdenes, un manejador de consultas está pensado para leer
    /// y devolver datos, no para cambiar el estado del dominio. Su respuesta se envuelve en
    /// <see cref="Result{T}"/> para representar tanto el éxito como un error.
    /// </remarks>
    public interface IQueryHandler<TQuery, TResponse> : IRequestHandler<TQuery, Result<TResponse>> where TQuery : IQuery<TResponse>
    {

    }
}
