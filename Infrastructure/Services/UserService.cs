using Core.DTOs;
using Core.DTOs.User;
using Core.Entities;
using Core.Interfaces.Auth;
using Core.Interfaces.Repository;
using Core.Interfaces.Service;
using Core.Request;
using Infrastructure.Helpers;
using Mapster;
using Microsoft.Extensions.Logging;
using OneOf;

namespace Infrastructure.Services;

public class UserService(
    IUserRepository userRepository, IJwtProvider jwtProvider, ILogger<UserService> logger) : IUserService
{
    public async Task<OneOf<string, ErrorResponse>> ChangeUserPassword(string email, ChangePasswordDto changePasswordDto, CancellationToken cancellationToken)
    {
        logger.LogInformation("Inicia cambio de contraseña para email {Email}", email);
        ValidateEmail(email);
        var user = await userRepository.GetUserByEmail(email, cancellationToken);
        if (user == null) return Helper.GenerateError("No se encontraron datos del usuario solicitado", Errors.NotFound);

        var isPasswordValid = BCrypt.Net.BCrypt.Verify(changePasswordDto.VerifyPassword, user.Password);
        if (!isPasswordValid) return Helper.GenerateError("La contraseña ingresada no coincide con la contraseña actual.", Errors.BadRequest);

        string updatedPasswd = BCrypt.Net.BCrypt.HashPassword(changePasswordDto.NewPassword);
        user.Password = updatedPasswd;
        var result = await userRepository.UpdateUserPassword(user, cancellationToken);

        return result > 0
            ? "Se realizo correctamente el cambio de contraseña"
            : Helper.GenerateError("Ocurrió un error al actualizar la contraseña", Errors.BadRequest);
    }

    public async Task<OneOf<Token, ErrorResponse>> CreateLoginToken(AuthenticateRequest authenticateRequest, CancellationToken cancellationToken)
    {
        logger.LogInformation("Iniciando creacion de token {@Request}", authenticateRequest);
        ValidateEmail(authenticateRequest.Email);
        var user = await userRepository.GetUserByEmail(authenticateRequest.Email, cancellationToken);

        if (user == null) return Helper.GenerateError("No se encontraron datos del usuario", "404");
        if (user.IsDeleted) return Helper.GenerateError("El usuario se encuentra eliminado", "409");
        if (user.IsBlocked) return Helper.GenerateError("El usuario se encuentra bloqueado", "409");

        if (!BCrypt.Net.BCrypt.Verify(authenticateRequest.Password, user.Password))
            return Helper.GenerateError("La contraseña no es valida!", "400");

        var token = jwtProvider.GenerateToken(user.Id.ToString(), user.Name);

        return new Token
        {
            BearerToken = token.BearerToken,
            ExpirationTime = token.ExpirationTime
        };
    }

    public async Task<OneOf<CreateUserResponseDto, ErrorResponse>> CreateUser(CreateUserRequest createUserRequest, CancellationToken cancellationToken)
    {
        var user = createUserRequest.Adapt<User>();
        var existUser = await userRepository.GetUserByEmail(user.Email, cancellationToken);
        if (existUser != null) return Helper.GenerateError("El usuario ya se encuentra registrado con ese Email!", "400");
        var createdUser = await userRepository.CreateUser(user, cancellationToken);
        return createdUser.Adapt<CreateUserResponseDto>();
    }

    public async Task<OneOf<CreateUserResponseDto, ErrorResponse>> UpdateUser(string email, UpdateUserDto updateUserDto, CancellationToken cancellationToken)
    {
        ValidateEmail(email);
        var user = await userRepository.GetUserByEmail(email, cancellationToken);
        if (user == null) return Helper.GenerateError("No se encontrarón datos del usuario", "404");

        var updatedUser = await userRepository.UpdateUser(user, cancellationToken);

        return updatedUser > 0
            ? user.Adapt<CreateUserResponseDto>()
            : Helper.GenerateError("No se ha podido actualizar los datos del usuario", "400");
    }

    public async Task<OneOf<List<CreateUserResponseDto>, ErrorResponse>> ListUsers(UserPaginationRequest userPaginationRequest, CancellationToken cancellationToken)
    {
        if (userPaginationRequest.Page <= 0 || userPaginationRequest.PageSize <= 0)
            return Helper.GenerateError("La página y el tamaño de la página no pueden ser negativas ni cero", "400");

        var userList = await userRepository.GetUsers(userPaginationRequest, cancellationToken);

        return userList.Count != 0
            ? userList.Adapt<List<CreateUserResponseDto>>()
            : Helper.GenerateError("No se encontraron datos", "204");
    }

    public async Task<OneOf<CreateUserResponseDto, ErrorResponse>> GetUser(string email, CancellationToken cancellationToken)
    {
        logger.LogInformation("Inicia busqueda del usuario {Email}", email);
        ValidateEmail(email);
        var user = await userRepository.GetUserByEmail(email, cancellationToken);
        if (user == null) return Helper.GenerateError("No se encontraron datos del usuario", "404");
        return user.Adapt<CreateUserResponseDto>();
    }

    private OneOf<string, ErrorResponse> ValidateEmail(string email)
    {
        logger.LogInformation("Iniciado validacion de email");
        if (!string.IsNullOrWhiteSpace(email) && email.Contains('@')) return email;
        return Helper.GenerateError($"Verifique que el Email: {email} sea correcto", "400");
    }
}
