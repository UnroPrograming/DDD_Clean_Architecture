using CleanArchitecture.Aplication.Abstractions.Email;
using CleanArchitecture.Domain.Alquileres;
using CleanArchitecture.Domain.Alquileres.Events;
using CleanArchitecture.Domain.Users;
using MediatR;

namespace CleanArchitecture.Aplication.Alquileres.ReservarAlquiler
{
    internal sealed class ReservarAlquilerDomainEventHandler : INotificationHandler<AlquilerReservadoDomainEvent>
    {
        private readonly IAlquilerRepository alquilerRepository;
        private readonly IUserRepository userRepository;
        private readonly IEmailService emailService;

        public ReservarAlquilerDomainEventHandler(IAlquilerRepository alquilerRepository, IUserRepository userRepository, IEmailService emailService)
        {
            this.alquilerRepository = alquilerRepository;
            this.userRepository = userRepository;
            this.emailService = emailService;
        }


        public async Task Handle(AlquilerReservadoDomainEvent notification, CancellationToken cancellationToken)
        {
            var alquiler = await alquilerRepository.GetByIdAsync(notification.AlquilerId, cancellationToken);
            if (alquiler == null)
            {
                return;
            }

            var user = await userRepository.GetByIdAsync(alquiler.UserId, cancellationToken);
            if (user == null)
            {
                return;
            }

            // Send email notification
            await emailService.SendEmailAsync(user.Email!, "Alquiler Reservado", "Su alquiler ha sido reservado.");
        }
    }
}
