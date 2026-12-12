using System;

namespace OrderSystem.entities;

public class Product
{
    private string _name;
    private decimal _price;

    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }

    public string Name
    {
        get { return _name; }
        set { _name = ValidateName(value); }
    }

    public decimal Price
    {
        get { return _price; }
        set { _price = ValidatePrice(value); }
    }

    private string ValidateName(string name)
    {
        return string.IsNullOrWhiteSpace(name) ? throw new Exception("Preencha o nome do produto corretamente!") : name;
    }

    private decimal ValidatePrice(decimal price)
    {
        return price > 0 ? price : throw new Exception("O preço deve ser maior que 0");
    }
}
