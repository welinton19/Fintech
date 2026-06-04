using Fintech.Domain.Exception;
using System.ComponentModel.DataAnnotations;

namespace Fintech.Domain.Entities;

public class User
{
    public long Id { get;private set; }
   
    public string? Name { get;private set; }
    
    public string? Cpf  { get;private set; }
   
    public string? Email { get;private set; }
   
    public DateOnly DataDeNascimento { get;private set; }
    
    public string? Cidade { get;private set; }
  
    public string? Logradouro { get;private set; }
    
    public string? Cep { get;private set; }
   
    public string? Estado { get;private set; }

    
    public string? PasswordHash { get;private set; }
   
    public string? Phone { get;private set; }

    public ICollection<PixKeyEntyti> PixKeys { get; set; } = new List<PixKeyEntyti>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public ICollection<Acount> Acounts { get; set; } = new List<Acount>();

    public User(){}

    public static User create(
        long id, 
        string name, 
        string cpf, 
        string email, 
        DateOnly dataDeNascimento, 
        string cidade, 
        string logradouro, 
        string cep, 
        string estado, 
        string passwordHash, 
        string phone
        )
    {
        ValidarIdadeMinima(dataDeNascimento);

        return new User
        {
            Id = id,
            Name = name,
            Cpf = cpf,
            Email = email,
            DataDeNascimento = dataDeNascimento,
            Cidade = cidade,
            Logradouro = logradouro,
            Cep = cep,
            Estado = estado,
            PasswordHash = passwordHash,
            Phone = phone,
        };

        
        
    }

    private static void ValidarIdadeMinima(DateOnly dataDeNascimento) 
    {
        var hoje = DateOnly.FromDateTime(DateTime.UtcNow);
        var idade = hoje.Year - dataDeNascimento.Year;

        if (dataDeNascimento.AddYears(idade) > hoje)
            idade--;

        if (idade < 18)
            throw new DomainException("O usuário deve ter pelo menos 18 anos de idade.");
    }

    public static User create(string name, 
        string cpf, 
        string email, 
        DateOnly dataDeNascimento, 
        string cidade, 
        string logradouro, 
        string cep, 
        string estado, 
        string v)
    {
        return create(0, name, cpf, email, dataDeNascimento, cidade, logradouro, cep, estado, v, null);
    }

    public void Update(string name,
        string cpf,
        string email,
        DateOnly dataDeNascimento,
        string cidade,
        string logradouro,
        string cep,
        string estado)
    {
        ValidarIdadeMinima(dataDeNascimento);
        Name = name;
        Cpf = cpf;
        Email = email;
        DataDeNascimento = dataDeNascimento;
        Cidade = cidade;
        Logradouro = logradouro;
        Cep = cep;
        Estado = estado;
    }
    public void UpdatePassword(string passwordHash)
    {
        PasswordHash = passwordHash;
    }
    public void UpdatePhone(string phone)
    {
        Phone = phone;
    } public void UpdateEmail(string email) { Email = email; }
}
