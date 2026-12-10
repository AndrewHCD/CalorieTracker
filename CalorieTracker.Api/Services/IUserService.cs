using CalorieTracker.Api.DTOs;

namespace CalorieTracker.Api.Services
{
    // An interface is a list of what the service can do
    // The controller only knows about this list
    // A service never returns HTTP things like NotFound() it returns data, or null
    // when nothing is found, and the controller decides which status code to send
    public interface IUserService
    {
        Task<UserDto> RegisterAsync(RegisterUserDto dto);   // throws an error if the name is already taken
        Task<UserDto?> LoginAsync(LoginDto dto);            // returns null if the name or password is wrong
        Task<UserDto?> UpdateProfileAsync(int id, UpdateProfileDto dto);   // null = user not found, throws if the birthday is not valid
        Task<UserDto?> GetByIdAsync(int id);                // returns null if the user does not exist
    }
}