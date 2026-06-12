using Fintech.Application.InterfaceService;
using Fintech.Application.UseCases.User.CreateUser;
using Fintech.Application.UseCases.User.UpdateUser;
using Fintech.Application.UseCases.User.Use;
using Fintech.Domain.IRepository;

namespace Fintech.Application.Service;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordService; 

    public UserService(IUserRepository userRepository, IPasswordService passwordService)
    {
        _userRepository = userRepository;
        _passwordService = passwordService;
    }

    public async Task<CreateUserResponse> CreateUserAsync(CreateUserRequest request)
    {
        if (string.IsNullOrEmpty(request.Name) ||
            string.IsNullOrEmpty(request.Email) ||
            string.IsNullOrEmpty(request.Cpf) ||
            string.IsNullOrEmpty(request.Password))
            throw new ArgumentException("Todos os campos são obrigatórios.");

        if (request.Password != request.ConfirmPassword)
            throw new ArgumentException("Senhas não conferem.");

        if (await _userRepository.GetByCpfAsync(request.Cpf) != null)
            throw new ArgumentException("CPF já cadastrado.");

        if (await _userRepository.GetByEmailAsync(request.Email) != null)
            throw new ArgumentException("Email já cadastrado.");

        
        var user = Domain.Entities.User.create(
            request.Name,
            request.Cpf,
            request.Email,
            request.DataDeNascimento,
            request.Cidade,
            request.Logradouro,
            request.Cep,
            request.Estado,
            _passwordService.Hash(request.Password),
            request.Phone
        );

        await _userRepository.CreateAsync(user);

        return new CreateUserResponse
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow)
        };
    }

    public async Task<bool> DeleteUserAsync(long id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null)
            throw new ArgumentException("Usuário não encontrado.");

        await _userRepository.DeleteAsync(id);
        return true;
    }

    public async Task<IEnumerable<UserResponse>> GetAllUsersAsync()
    {
        var allUsers = await _userRepository.GetAllUsersAsync();
        return allUsers.Select(u => new UserResponse
        {
            Name = u.Name,
            Email = u.Email,
            Cidade = u.Cidade,
            Logradouro = u.Logradouro,
            Cep = u.Cep,
            Estado = u.Estado,
            Cpf = u.Cpf
        });
    }

    public async Task<UserResponse> GetUserByCpfAsync(string cpf)
    {
        var user = await _userRepository.GetByCpfAsync(cpf);
        if (user == null)
            throw new ArgumentException("Usuário não encontrado.");

        return MapToResponse(user);
    }

    public async Task<UserResponse> GetUserByEmailAsync(string email)
    {
        var user = await _userRepository.GetByEmailAsync(email);
        if (user == null)
            throw new ArgumentException("Usuário não encontrado.");

        return MapToResponse(user);
    }

    public async Task<UserResponse> GetUserByIdAsync(long id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null)
            throw new ArgumentException("Usuário não encontrado.");

        return MapToResponse(user);
    }

    public async Task<UpdateUserResponse> UpdateUserAsync(UserUpdateRequest request)
    {
        var user = await _userRepository.GetByIdAsync(request.Id);
        if (user == null)
            throw new ArgumentException("Usuário não encontrado.");

        user.Name = request.Name;
        user.Email = request.Email;
        user.Cidade = request.Cidade;
        user.Logradouro = request.Logradouro;
        user.Cep = request.Cep;
        user.Estado = request.Estado;

        await _userRepository.UpdateAsync(user);

        return new UpdateUserResponse
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email
        };
    }

   
    private static UserResponse MapToResponse(Domain.Entities.User user) =>
        new UserResponse
        {
            Name = user.Name,
            Email = user.Email,
            Cidade = user.Cidade,
            Logradouro = user.Logradouro,
            Cep = user.Cep,
            Estado = user.Estado,
            Cpf = user.Cpf
        };
}
