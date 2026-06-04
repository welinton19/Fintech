using Fintech.Application.UseCases.User.CreateUser;
using Fintech.Application.UseCases.User.UpdateUser;
using Fintech.Application.UseCases.User.Use;

namespace Fintech.Application.InterfaceService;

public interface IUserService
{
    Task<CreateUserResponse> CreateUserAsync(CreateUserRequest request);
    Task<UserResponse> GetUserByIdAsync(long id);
    Task<IEnumerable<UserResponse>> GetAllUsersAsync();
    Task<UserResponse> GetUserByEmailAsync(string email);
    Task<UserResponse> GetUserByCpfAsync(string cpf);
    Task<UpdateUserResponse> UpdateUserAsync(UserUpdateRequest request);
    Task<bool> DeleteUserAsync(long id);
}
