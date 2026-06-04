using Fintech.Domain.IRepository;

namespace Fintech.Application.UseCases.User.GetUserById;

public class GetUserByIdUseCase
{
    private readonly IUserRepository _userRepository;
    public GetUserByIdUseCase(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }
    public async Task<GetUserByIdReponse> ExecuteAsync(GetUserByIdReponse response)
    {
        var user = await _userRepository.GetByIdAsync(response.Id);
        return new GetUserByIdReponse
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email
        };
    }
}
