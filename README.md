# Order System – C#

A console application developed in C# to simulate an order management system, applying Object-Oriented Programming (OOP) concepts and fundamental C# features.

## UML Class Diagram

The project was designed using a UML class diagram to represent the relationships between entities and organize the system structure.

![UML](./img/umlOrder.png)

## Features & Concepts

- **Object-Oriented Programming (OOP):** Classes, objects, encapsulation, and inheritance concepts.
- **Constructors:** Use of public and private constructors and `init` accessors.
- **Composition:** Relationships between orders, clients, products, and order items.
- **Enums:** Order status management using enumerated types.
- **Exception Handling:** Throwing and handling exceptions.
- **Method Overriding:** Custom implementation of `ToString()`.
- **StringBuilder:** Efficient string manipulation for generating order summaries.
- **Parsing:** Converting string values into appropriate data types.
- **DateTimeOffset:** Handling date and time with UTC storage and local time conversion.

## Technologies

- C#
- .NET
- Object-Oriented Programming
- UML

## Project Structure

```
OrderSystem/
├── entities/
│   ├── enums/
│   │   └── OrderStatus.cs
│   ├── Client.cs
│   ├── Order.cs
│   ├── OrderItem.cs
│   └── Product.cs
└── Program.cs
```

## How to run on terminal

Make sure you have .NET SDK installed, then follow the steps below

```
git clone https://github.com/rodrigodvalente/oop-order-system
cd oop-order-system
dotnet restore
dotnet run 
``` 

## Date and Time Best Practices

The project uses `DateTimeOffset` to represent order timestamps, storing moments in UTC and converting them to the `America/Sao_Paulo` time zone when displaying order information.

This approach helps maintain consistency when handling dates and times across different time zones.

## Purpose

This project was developed as a practical exercise to reinforce C# fundamentals, object-oriented programming, class relationships, and good programming practices.
