using CleanArchitecture.Domain.Abstractions;
using MediatR;

namespace CleanArchitecture.Aplication.Abstractions.Messaging
{
    /// <summary>
    /// Representa una orden de la aplicación que solicita una acción y no devuelve datos adicionales.
    /// </summary>
    /// <remarks>
    /// Una orden expresa una intención, por ejemplo confirmar un alquiler. Su ejecución puede
    /// modificar el estado del sistema y la realiza un <see cref="ICommandHandler{TCommand}"/>.
    /// MediatR la trata como una solicitud cuyo resultado es <see cref="Result"/>.
    /// </remarks>
    public interface ICommand : IRequest<Result>, IBaseCommand
    {
    }

    /// <summary>
    /// Representa una orden de la aplicación que, además de su resultado, devuelve un valor.
    /// </summary>
    /// <typeparam name="TResponse">Tipo del valor que devuelve la ejecución de la orden.</typeparam>
    /// <remarks>
    /// Se usa cuando el caso de uso necesita devolver un dato, como el identificador de una entidad
    /// recién creada. El resultado se envuelve en <see cref="Result{T}"/> para representar
    /// tanto el éxito como un error.
    /// </remarks>
    public interface ICommand<TResponse> : IRequest<Result<TResponse>>, IBaseCommand
    {
    }

    /// <summary>
    /// Interfaz marcadora común a todas las órdenes, tengan o no un valor de respuesta.
    /// </summary>
    /// <remarks>
    /// No define operaciones. Permite identificar y tratar de forma común las órdenes de la
    /// aplicación, por ejemplo al configurar comportamientos de MediatR.
    /// </remarks>
    public interface IBaseCommand
    {

    }
}
