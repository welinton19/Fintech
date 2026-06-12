namespace Fintech.Application.UseCases.User.Use;

public class UserResponse
{
    public string Name { get; set; }
    public string Cpf { get; set; }
    public string Email { get; set; }
    public string Cidade { get; set; }
    public string Logradouro { get; set; }
    public string Cep { get; set; }
    public string Estado { get; set; }
    public string PasswordHash { get; set; }
}
