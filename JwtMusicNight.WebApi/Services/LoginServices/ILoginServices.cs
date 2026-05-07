using JwtMusicNight.WebApi.Dtos;

namespace JwtMusicNight.WebApi.Services.LoginServices
{
    public interface ILoginServices
    {
        Task<string> LoginAsync(LoginDto loginDto);
    }
}
