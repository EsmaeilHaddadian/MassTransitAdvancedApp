namespace MassTransitAdvancedApp.Messages
{
    public interface IOrderSubmitted
    {
        Guid OrderId { get; }
        DateTime Timestamp { get; }
    }
}
