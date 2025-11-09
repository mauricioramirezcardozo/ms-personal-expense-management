using Core.DTOs.User;
using Core.Entities;
using Core.Request;

namespace Core.Interfaces.Repository;

public interface IUserRepository
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="email"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task<User> GetUserByEmail(string email, CancellationToken cancellationToken);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="user"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task<int> UpdateUserPassword(User user, CancellationToken cancellationToken);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="user"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task<User> CreateUser(User user, CancellationToken cancellationToken);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="email"></param>
    /// <param name="updateUserDto"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task<int> UpdateUser(User user, CancellationToken cancellationToken);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="userPaginationRequest"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task<List<User>> GetUsers(UserPaginationRequest userPaginationRequest, CancellationToken cancellationToken);
}