namespace Fintech.Application.InterfaceService;

public interface IPasswordService
{
    string Hash(string password);
    bool Verify(string password, string hashedPassword);
}
