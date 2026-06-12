using Fintech.Domain.Entities;
using Fintech.Domain.IRepository;

namespace Fintech.Application.UseCases.Account.CreayeAcount;

public class CreateAccountUseCase
{
    private readonly IAcountRepository _accountRepository;
    public CreateAccountUseCase(IAcountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }
    public async Task<CreateAccountResponse> Execute(CreateAccountRequest request)
    {
        var account = new Acount
        {
            UserId = request.UserId,
            Currency = request.Currency,
            Balance = request.Balance,
            IsActived = request.IsActived,
            CrateCount = request.CreateCount
        };
        var createdAccount = await _accountRepository.CreateAsync(account);
        return new CreateAccountResponse
        {
            Id = createdAccount.Id,
            UserId = createdAccount.UserId,
            Currency = createdAccount.Currency,
            Balance = createdAccount.Balance,
            IsActived = createdAccount.IsActived,
            CrateCount = createdAccount.CrateCount
        };
    }
}
