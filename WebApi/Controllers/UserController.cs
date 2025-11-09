using Core.DTOs;
using Core.DTOs.User;
using Core.Interfaces.Service;
using Core.Request;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;

namespace WebApi.Controllers;

public class UserController(
    IUserService userService, IValidator<CreateUserRequest> createUserRequestValidator,
    IValidator<UpdateUserDto> updateUserValidator) : BaseApiController
{
    /// <summary>
    /// Metodo para crar un nuevo usuario
    /// </summary>
    /// <param name="createUserRequest">Parametros necesarios para la creacion de un usuario</param>
    /// <param name="cancellationToken">Token de cancelacion</param>
    /// <returns>Devuelve el usuario creado</returns>
    [HttpPost("/v1/personal-expense/user")]
    [ProducesResponseType(typeof(CreateUserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(IEnumerable<FluentValidation.Results.ValidationFailure>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest createUserRequest, CancellationToken cancellationToken)
    {
        var resultValidator = await createUserRequestValidator.ValidateAsync(createUserRequest, cancellationToken);
        if (!resultValidator.IsValid) return BadRequest(resultValidator.Errors.Select(x => new { x.PropertyName, x.ErrorMessage }));

        var result = await userService.CreateUser(createUserRequest, cancellationToken);
        return result.Match<IActionResult>(
            success => Ok(success),
            error => StatusCode(int.Parse(error.StatusCode), error)
        );
    }

    /// <summary>
    /// Método para actualizar la contraseña
    /// </summary>
    /// <param name="email">Email del usuario a actualizar</param>
    /// <param name="changePasswordDto">Parametros necesarios para realizar el cambio de contraseña</param>
    /// <param name="cancellationToken">Token de cancelacion</param>
    /// <returns>Devuelve un string de la descripcion del proceso</returns>
    [HttpPut("/v1/personal-expense/update-password")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(IEnumerable<FluentValidation.Results.ValidationFailure>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateUserPassword([FromQuery] string email, [FromBody] ChangePasswordDto changePasswordDto, CancellationToken cancellationToken)
    {
        var result = await userService.ChangeUserPassword(email, changePasswordDto, cancellationToken);
        return result.Match<IActionResult>(
            success => Ok(success),
            error => StatusCode(int.Parse(error.StatusCode), error)
        );
    }

    /// <summary>
    /// Metodo para actualizar los datos de un usuario
    /// </summary>
    /// <param name="email">Email del usuario</param>
    /// <param name="updateUserDto">Parametros que seran actualizados</param>
    /// <param name="cancellationToken">Token de cancelacion</param>
    /// <returns></returns>
    [HttpPut("/v1/personal-expense/user")]
    [ProducesResponseType(typeof(CreateUserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(IEnumerable<FluentValidation.Results.ValidationFailure>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateUser([FromQuery] string email, [FromBody] UpdateUserDto updateUserDto, CancellationToken cancellationToken)
    {
        var resultValidator = await updateUserValidator.ValidateAsync(updateUserDto, cancellationToken);
        if (!resultValidator.IsValid) return BadRequest(resultValidator.Errors.Select(x => new { x.PropertyName, x.ErrorMessage }));

        var result = await userService.UpdateUser(email, updateUserDto, cancellationToken);
        return result.Match<IActionResult>(
            success => Ok(success),
            error => StatusCode(int.Parse(error.StatusCode), error)
        );
    }

    /// <summary>
    /// Método para generar token de autenticacion
    /// </summary>
    /// <param name="authenticateRequest">Parametros necesarios para la creacion del token</param>
    /// <param name="cancellationToken">Token de cancelacion</param>
    /// <returns>Devuelve los datos del token</returns>
    [HttpPost("/v1/personal-expense/login")]
    [ProducesResponseType(typeof(Token), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(IEnumerable<FluentValidation.Results.ValidationFailure>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GenerateToken([FromBody] AuthenticateRequest authenticateRequest, CancellationToken cancellationToken)
    {
        var result = await userService.CreateLoginToken(authenticateRequest, cancellationToken);
        return result.Match<IActionResult>(
            success => Ok(success),
            error => StatusCode(int.Parse(error.StatusCode), error)
        );
    }

    /// <summary>
    /// Metodo para obtener todos los usuarios
    /// </summary>
    /// <param name="userPaginationRequest">Parametros necesarios para obtener los usuarios</param>
    /// <param name="cancellationToken">Token de cancelacion</param>
    /// <returns>Devuelve los datos de todos los usuarios</returns>
    [HttpGet("/v1/personal-expense/users")]
    [ProducesResponseType(typeof(IEnumerable<CreateUserResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllUsers([FromQuery] UserPaginationRequest userPaginationRequest, CancellationToken cancellationToken)
    {
        var result = await userService.ListUsers(userPaginationRequest, cancellationToken);
        return result.Match<IActionResult>(
            success => Ok(success),
            error => StatusCode(int.Parse(error.StatusCode), error)
        );
    }

    /// <summary>
    /// Metodo para obtener todos los usuarios
    /// </summary>
    /// <param name="email">Email para obtener los datos del usuario</param>
    /// <param name="cancellationToken">Token de cancelacion</param>
    /// <returns>Devuelve los datos del usuario</returns>
    [HttpGet("/v1/personal-expense/user/{email}")]
    [ProducesResponseType(typeof(CreateUserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetUser([FromRoute] string email, CancellationToken cancellationToken)
    {
        var result = await userService.GetUser(email, cancellationToken);
        return result.Match<IActionResult>(
            success => Ok(success),
            error => StatusCode(int.Parse(error.StatusCode), error)
        );
    }
}