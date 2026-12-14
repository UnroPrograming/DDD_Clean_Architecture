using CleanArchitecture.Aplication.Abstractions.Clock;
using CleanArchitecture.Aplication.Abstractions.Messaging;
using CleanArchitecture.Domain.Abstractions;
using CleanArchitecture.Domain.Alquileres;
using CleanArchitecture.Domain.Users;
using CleanArchitecture.Domain.Users.UserErrors;
using CleanArchitecture.Domain.Vehiculos;
using CleanArchitecture.Domain.Vehiculos.VehiculoErrors;

namespace CleanArchitecture.Aplication.Alquileres.ReservarAlquiler
{
    internal sealed class ReservarAlquilerCommandHandler : ICommandHandler<ReservarAlquilerCommand, Guid>
    {
        private readonly IUserRepository _userRepository;
        private readonly IVehiculoRepository _vehiculoRepository;
        private readonly IAlquilerRepository _alquilerRepository;

        //Deberíamos referenciarlo mediante una interfaz
        private readonly PrecioService _precioService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateTimeProvider _dateTimeProvider;

        public ReservarAlquilerCommandHandler(
            IUserRepository userRepository,
            IVehiculoRepository vehiculoRepository,
            IAlquilerRepository alquilerRepository,
            PrecioService precioService,
            IUnitOfWork unitOfWork,
            IDateTimeProvider dateTimeProvider)
        {
            _userRepository = userRepository;
            _vehiculoRepository = vehiculoRepository;
            _alquilerRepository = alquilerRepository;
            _precioService = precioService;
            _unitOfWork = unitOfWork;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<Result<Guid>> Handle(ReservarAlquilerCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.userId, cancellationToken);
            if (user == null)
            {
                return Result.Failure<Guid>(UserErrors.UserNotFound);
            }

            var vehiculo = await _vehiculoRepository.GetByIdAsync(request.vehiculoId, cancellationToken);
            if (vehiculo == null)
            {
                return Result.Failure<Guid>(VehiculoErrors.VehiculoNotFound);
            }

            var duracion = RangoFechas.Create(request.fechaInicio, request.fechaFin);
            if (await _alquilerRepository.IsOverlappongAsync(vehiculo, duracion, cancellationToken))
            {
                return Result.Failure<Guid>(AlquilerErrors.Overlap);
            }

            var alquiler = Alquiler.Reservar(vehiculo, user.Id, duracion, _dateTimeProvider.currentDateTime, _precioService);
            if (alquiler.IsFailure)
            {
                return Result.Failure<Guid>(alquiler.Error);
            }

            _alquilerRepository.Add(alquiler.Value);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return alquiler.Value.Id;
        }
    }
}
