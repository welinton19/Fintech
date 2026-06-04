namespace Fintech.Application.UseCases.User.UpdateUser;

public class UserUpdateRequest
{
    public long Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Cidade { get; set; }
    public string Logradouro { get; set; }
    public string Cep { get; set; }
    public string Estado { get; set; }


}
