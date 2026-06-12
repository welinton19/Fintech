using Fintech.Application.InterfaceService;

using Fintech.Domain.IRepository;

namespace Fintech.Application.UseCases.User.CreateUser;

public class CreateUserUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordService _passwordService; 

    public CreateUserUseCase(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IPasswordService passwordService)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _passwordService = passwordService;
    }

    public async Task<CreateUserResponse> ExecuteAsync(CreateUserRequest request)
    {
        if (request.Password != request.ConfirmPassword)
            throw new ArgumentException("Senha e confirmação não conferem.");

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
        await _unitOfWork.CommitAsync();

        return new CreateUserResponse
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
        };
    }
}