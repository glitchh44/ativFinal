using System;
using System.ComponentModel.DataAnnotations;

namespace Universidade.Application.ViewModels
{
    public class StudentVM
    {
        public Guid Id { get; set; }

        [Required, StringLength(120)]
        public string Name { get; set; } = "";

        [Required, StringLength(20), Display(Name = "RA")]
        public string RegistrationNumber { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required, DataType(DataType.Date), Display(Name = "Data de Nascimento")]
        public DateTime BirthDate { get; set; }
    }
}
