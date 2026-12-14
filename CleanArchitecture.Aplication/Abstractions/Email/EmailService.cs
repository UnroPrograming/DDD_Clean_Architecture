namespace CleanArchitecture.Aplication.Abstractions.Email
{
    public interface IEmailService
    {
        Task SendEmailAsync(Domain.Users.Email to, string subject, string body);
    }
}
