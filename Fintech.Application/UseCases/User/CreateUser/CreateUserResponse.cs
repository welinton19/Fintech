namespace Fintech.Application.UseCases.User.CreateUser;

public class CreateUserResponse
{
    public long Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public DateOnly CreatedAt { get; set; }
}
