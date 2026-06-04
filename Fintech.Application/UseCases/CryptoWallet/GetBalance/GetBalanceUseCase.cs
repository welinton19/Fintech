using Fintech.Domain.IRepository;

namespace Fintech.Application.UseCases.CryptoWallet.GetBalance;

public class GetBalanceUseCase
{
   private readonly IAcountRepository _acountRepository;

    public GetBalanceUseCase(IAcountRepository acountRepository)
    {
        _acountRepository = acountRepository;
    }
    
    

    internal async Task GetTaskAsync(GetBalanceRequest request, GetBalanceResponse response)
    {
        var acount = await _acountRepository.GetByIdAsync(request.AcountId);
        if (acount is null)
        {
            throw new Exception("Acount not found");
        }
        response.AcountId = acount.Id;
        response.Balance = acount.Balance;
    }
}
