using VideoStreamingApp.Application.DTOs.Requests;
using VideoStreamingApp.Application.DTOs.Responses;
using VideoStreamingApp.Application.Services.Interfaces;

namespace VideoStreamingApp.Application.Services.Implementations
{
    public class AuthService : IAuthService
    {
        public AuthResponse Login(LoginRequest request)
        {
            // TODO: Validate user, generate JWT
            return new AuthResponse();
        }

        public AuthResponse Register(RegisterUserRequest request)
        {
            // TODO: Create user, generate JWT
            return new AuthResponse();
        }
    }
}
