namespace CleanArchitecture.Aplication.Abstractions.Clock
{
    public interface IDateTimeProvider
    {
        DateTime currentDateTime { get; }
    }
}
