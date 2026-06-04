using Fintech.Domain.Entities;
using Fintech.Domain.IRepository;
using Konscious.Security.Cryptography;
using Org.BouncyCastle.Crypto.Generators;

namespace Fintech.Application.UseCases.User.CreateUser;

public class CreateUseUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateUseUseCase(IUserRepository userRepository, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateUserResponse> ExecuteAsync(CreateUserRequest request)
    {
        if(request.Password != request.ConfirmPassword)
            throw new Exception("Password and Confirm Password do not match.");

        if(await _userRepository.GetByCpfAsync(request.Cpf) != null)
            throw new Exception("User with this CPF already exists.");

        if(await _userRepository.GetByEmailAsync(request.Email) != null)
            throw new Exception("User with this email already exists.");

        var user = Domain.Entities.User.create(
            request.Name,
            request.Cpf,
            request.Email,
            request.DataDeNascimento,
            request.Cidade,
            request.Logradouro,
            request.Cep,
            request.Estado,
            HashPassword(request.Password)
            
            );

        await _userRepository.CreateAsync(user);
        await _unitOfWork.CommitAsync();


        return new CreateUserResponse
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
        };
    }

    private string HashPassword(string password)
    {
        // Use a secure hashing algorithm like Argon2
        var salt = new byte[16];
        new Random().NextBytes(salt);
        var pepper = new byte[32];
        new Random().NextBytes(pepper);
        


        return password;

    }
}
