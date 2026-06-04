using Fintech.Domain.IRepository;

namespace Fintech.Application.UseCases.User.UpdateUser;

public class UpdateUserUseCase
{
    private readonly IUserRepository _userRepository;

    public UpdateUserUseCase(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UpdateUserResponse> Execute(UpdateUserResponse request)
    {
        var user = await _userRepository.GetByIdAsync(request.Id);
        if (user == null)
        {
            throw new Exception("Usuário não encontrado.");
        }

        user.Update(request.Name, request.Cpf, request.Email, request.DataDeNascimento, request.Cidade, request.Logradouro, request.Cep, request.Estado);

        await _userRepository.UpdateAsync(user);

        return new UpdateUserResponse
        {
            Id = user.Id,
            Name = user.Name,
            Cpf = user.Cpf,
            Email = user.Email,
            DataDeNascimento = user.DataDeNascimento,
            Cidade = user.Cidade,
            Logradouro = user.Logradouro,
            Cep = user.Cep,
            Estado = user.Estado
        };
    }
}
