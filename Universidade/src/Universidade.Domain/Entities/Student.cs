using System;

namespace Universidade.Domain.Entities;

public class Student
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = "";
    public string RegistrationNumber { get; private set; } = "";
    public string Email { get; private set; } = "";
    public DateTime BirthDate { get; private set; }

    // Construtor exigido pelo EF Core
    private Student() { }

    public Student(string name, string registrationNumber, string email, DateTime birthDate)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Nome inválido");
        if (string.IsNullOrWhiteSpace(registrationNumber)) throw new ArgumentException("RA inválido");
        if (!email.Contains('@')) throw new ArgumentException("Email inválido");

        Name = name.Trim();
        RegistrationNumber = registrationNumber.Trim();
        Email = email.Trim();
        BirthDate = birthDate.Date;
    }

    public void Update(string name, string email, DateTime birthDate)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Nome inválido");
        if (!email.Contains('@')) throw new ArgumentException("Email inválido");

        Name = name.Trim();
        Email = email.Trim();
        BirthDate = birthDate.Date;
    }
}
