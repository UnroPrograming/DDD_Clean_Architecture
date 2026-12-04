using CleanArchitecture.Domain.Abstractions;
using MediatR;

namespace CleanArchitecture.Aplication.Abstractions.Messaging
{
    /// <summary>
    /// Representa una consulta de la aplicación que solicita datos sin expresar una modificación.
    /// </summary>
    /// <typeparam name="TResponse">Tipo de datos que devuelve la consulta.</typeparam>
    /// <remarks>
    /// Por ejemplo, puede solicitar los detalles de un alquiler. La consulta la procesa un
    /// <see cref="IQueryHandler{TQuery, TResponse}"/> y devuelve un <see cref="Result{T}"/>
    /// para indicar el éxito con datos o comunicar un error.
    /// </remarks>
    public interface IQuery<TResponse> : IRequest<Result<TResponse>>
    {
    }
}
