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
  
    public string? Lagradouro { get;private set; }
    
    public string? Cep { get;private set; }
   
    public string? Estado { get;private set; }

    
    public string? PasswordHash { get;private set; }
   
    public string? Phone { get;private set; }

    public ICollection<PixKey> PixKeys { get; set; } = new List<PixKey>();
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
        string lagradouro, 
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
            Lagradouro = lagradouro,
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

    
    
}
