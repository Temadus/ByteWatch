namespace ByteWatch.Api.Interfaces;

public interface IUserService
{
    Task<bool> DeleteAsync(string userId);
}