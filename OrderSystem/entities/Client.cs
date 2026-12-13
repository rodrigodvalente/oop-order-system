using System;

namespace OrderSystem.entities;

public class Client
{
    private string _name;
    private string _email;
    private DateTime _birthDate;

    public Client(string name, string email, DateTime birthDate)
    {
        Name = name;
        Email = email;
        BirthDate = birthDate;
    }

    public string Name
    {
        get { return _name; }
        set { _name = ValidateName(value); }
    }

    public string Email
    {
        get { return _email; }
        set { _email = ValidateEmail(value); }
    }

    public DateTime BirthDate
    {
        get { return _birthDate; }
        init { _birthDate = ValidateBirthDate(value); }
    }

    public override string ToString()
    {
        return $"Client: {_name} ({_birthDate.ToString("dd/MM/yyyy")}) - {_email}";
    }

    private string ValidateName(string name)
    {
        return string.IsNullOrWhiteSpace(name) ? throw new Exception("Nome deve ser preenchido corretamente") : name;
    }

    private string ValidateEmail(string email)
    {
        return email.Contains('@') ? email : throw new Exception("Digite o e-mail corretamente");
    }

    private DateTime ValidateBirthDate(DateTime date)
    {
        return date.AddYears(18) <= DateTime.Now ? date : throw new Exception("Deve ser maior de 18 anos");
    }
}
