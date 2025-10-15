namespace WanderPaws.Application.Interfaces
{
    public interface ICurrentUserService
    {
        string Email { get; }
        int UserId { get; }
        bool IsAuthenticated { get; }
    }
}
