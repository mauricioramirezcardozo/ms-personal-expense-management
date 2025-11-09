using Core.DTOs;
using Core.DTOs.User;
using Core.Request;
using OneOf;

namespace Core.Interfaces.Service;

public interface IUserService
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="email"></param>
    /// <param name="changePasswordDto"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task<OneOf<string, ErrorResponse>> ChangeUserPassword(string email, ChangePasswordDto changePasswordDto, CancellationToken cancellationToken);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="authenticateRequest"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task<OneOf<Token, ErrorResponse>> CreateLoginToken(AuthenticateRequest authenticateRequest, CancellationToken cancellationToken);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="createUserRequest"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task<OneOf<CreateUserResponseDto, ErrorResponse>> CreateUser(CreateUserRequest createUserRequest, CancellationToken cancellationToken);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="email"></param>
    /// <param name="updateUserDto"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task<OneOf<CreateUserResponseDto, ErrorResponse>> UpdateUser(string email, UpdateUserDto updateUserDto, CancellationToken cancellationToken);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="userPaginationRequest"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task<OneOf<List<CreateUserResponseDto>, ErrorResponse>> ListUsers(UserPaginationRequest userPaginationRequest, CancellationToken cancellationToken);
    public Task<OneOf<CreateUserResponseDto, ErrorResponse>> GetUser(string email, CancellationToken cancellationToken);

}
