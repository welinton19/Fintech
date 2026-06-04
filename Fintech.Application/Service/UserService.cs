using Fintech.Application.InterfaceService;
using Fintech.Application.UseCases.User.CreateUser;
using Fintech.Application.UseCases.User.UpdateUser;
using Fintech.Application.UseCases.User.Use;
using Fintech.Domain.IRepository;

namespace Fintech.Application.Service;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public Task<CreateUserResponse> CreateUserAsync(CreateUserRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteUserAsync(long id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<UserResponse>> GetAllUsersAsync()
    {
        throw new NotImplementedException();
    }

    public Task<UserResponse> GetUserByCpfAsync(string cpf)
    {
        throw new NotImplementedException();
    }

    public Task<UserResponse> GetUserByEmailAsync(string email)
    {
        throw new NotImplementedException();
    }

    public Task<UserResponse> GetUserByIdAsync(long id)
    {
        throw new NotImplementedException();
    }

    public Task<UpdateUserResponse> UpdateUserAsync(UserUpdateRequest request)
    {
        throw new NotImplementedException();
    }
}
