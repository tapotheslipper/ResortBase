namespace ResortBase.Services
{
    public interface ISubscriberService
    {
        Task<bool> SubscribeAsync(string email);
    }
}