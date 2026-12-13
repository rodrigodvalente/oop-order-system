using System;

namespace OrderSystem.entities;

public class OrderItem
{
    public Product Product { get; set; }
    private int _quantity;

    public OrderItem(int quantity, Product product)
    {
        Quantity = quantity;
        Product = product;
    }

    public int Quantity
    {
        get { return _quantity; }
        init { _quantity = ValidateQuantity(value); }
    }

    public override string ToString()
    {
        return $"{Product.Name}, ${Product.Price:F2}, Quantity: {_quantity}, Subtotal: ${SubTotal()}";
    }

    public decimal SubTotal()
    {
        return Product.Price * _quantity;
    }

    private int ValidateQuantity(int quantity)
    {
        return quantity > 0 ? quantity : throw new Exception("Quantidade deve ser positiva");
    }
}
