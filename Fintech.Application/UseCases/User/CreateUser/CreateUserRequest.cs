namespace Fintech.Application.UseCases.User.CreateUser;

public class CreateUserRequest
{
    public string Name { get; set; }
    public string Cpf { get; set; }
    public string Email { get; set; }
    public DateOnly DataDeNascimento { get; set; }
    public string Cidade { get; set; }
    public string Logradouro { get; set; }
    public string Cep { get; set; }
    public string Estado { get; set; }
    public string Password { get; set; }
    public string ConfirmPassword { get; set; }
    public string Phone { get; set; }
}
