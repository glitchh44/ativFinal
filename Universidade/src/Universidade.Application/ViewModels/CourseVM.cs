using System;
using System.ComponentModel.DataAnnotations;

namespace Universidade.Application.ViewModels
{
    public class CourseVM
    {
        public Guid Id { get; set; }

        [Required, StringLength(120)]
        public string Name { get; set; } = "";

        [Required, StringLength(20), Display(Name = "Código")]
        public string Code { get; set; } = "";

        [Range(1, 40), Display(Name = "Créditos")]
        public int Credits { get; set; } = 4;

        [Required, StringLength(80), Display(Name = "Departamento")]
        public string Department { get; set; } = "";
    }
}
