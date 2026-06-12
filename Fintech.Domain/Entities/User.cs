using Fintech.Domain.Exception;
using System.ComponentModel.DataAnnotations;

namespace Fintech.Domain.Entities;

public class User
{
    public long Id { get; set; }
   
    public string? Name { get; set; }
    
    public string? Cpf  { get;set; }
   
    public string? Email { get; set; }
   
    public DateOnly DataDeNascimento { get; set; }
    
    public string? Cidade { get; set; }
  
    public string? Logradouro { get; set; }
    
    public string? Cep { get; set; }
   
    public string? Estado { get; set; }

    
    public string? PasswordHash { get; set; }
   
    public string? Phone { get; set; }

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
        string passwordHash,
        string phone)
    {
        return create(0, name, cpf, email, dataDeNascimento, cidade, logradouro, cep, estado, passwordHash, phone);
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
