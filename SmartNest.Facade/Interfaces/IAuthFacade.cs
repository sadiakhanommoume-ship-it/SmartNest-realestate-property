using SmartNest.Entities.Dtos;
using SmartNest.Framework.Helpers;

namespace SmartNest.Facade.Interfaces;

public interface IAuthFacade
{
    Task<ServiceResult<string>> RegisterAsync(RegisterDto dto);
    Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginDto dto);            // API (JWT token)
    Task<ServiceResult<UserSessionDto>> ValidateCredentialsAsync(LoginDto dto); // Website (cookie login)
}
