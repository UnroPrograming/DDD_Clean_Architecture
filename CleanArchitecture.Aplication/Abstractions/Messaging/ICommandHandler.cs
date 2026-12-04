using CleanArchitecture.Domain.Abstractions;
using MediatR;

namespace CleanArchitecture.Aplication.Abstractions.Messaging
{
    /// <summary>
    /// Define el manejador de una orden que no devuelve datos adicionales.
    /// </summary>
    /// <typeparam name="TCommand">Tipo de orden que ejecuta este manejador.</typeparam>
    /// <remarks>
    /// Cada manejador implementa el caso de uso asociado a su orden. Puede coordinar repositorios
    /// y el dominio para realizar la operación; el resultado comunica si terminó correctamente o
    /// si ocurrió un error. Esta variante es interna al ensamblado de aplicación.
    /// </remarks>
    internal interface ICommandHandler<TCommand> : IRequestHandler<TCommand, Result> where TCommand : ICommand
    {
    }

    /// <summary>
    /// Define el manejador de una orden que devuelve un valor además de su resultado.
    /// </summary>
    /// <typeparam name="TCommand">Tipo de orden que ejecuta este manejador.</typeparam>
    /// <typeparam name="TResponse">Tipo del valor que devuelve la ejecución de la orden.</typeparam>
    /// <remarks>
    /// El manejador contiene la lógica de aplicación del caso de uso y devuelve un
    /// <see cref="Result{T}"/>, que representa un éxito con valor o un error.
    /// </remarks>
    public interface ICommandHandler<TCommand, TResponse> : IRequestHandler<TCommand, Result<TResponse>> where TCommand : ICommand<TResponse>
    {

    }
}
