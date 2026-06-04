namespace Fintech.Application.UseCases.User.Use;

public class UserRequest
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Cidade { get; set; }
    public string Logradouro { get; set; }
    public string Cep { get; set; }
    public string Estado { get; set; }
    public string Password { get; set; }
}
