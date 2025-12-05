using FluentValidation;
using SistemaManejoEmpleados.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaManejoEmpleados.Domain.FluentDataValidator
{
    public class DepartamentosValidator : AbstractValidator<Departamentos>
    {
        public DepartamentosValidator()
        {
            RuleFor(x => x.Nombre)
                .NotNull().WithMessage("El nombre del departamento es obligatorio.")
                .NotEmpty().WithMessage("El nombre del departamento no puede estar vacío.")
                .Matches(@"^[a-zA-ZñÑáéíóúÁÉÍÓÚ\s]+$")
                    .WithMessage("El nombre solo puede contener letras y espacios.")
                .MaximumLength(150)
                    .WithMessage("El nombre no puede exceder los 150 caracteres.");

            RuleFor(x => x.Descripcion)
                .NotNull().WithMessage("La descripción es obligatoria.")
                .NotEmpty().WithMessage("La descripción no puede estar vacía.")
                .MaximumLength(500)
                    .WithMessage("La descripción no puede exceder los 500 caracteres.");

            RuleFor(x => x.FechaCreacion)
                .NotNull().WithMessage("La fecha de creación es obligatoria.")
                .Must(f => f.Date <= DateTime.Now.Date)
                    .WithMessage("La fecha de creación no puede ser una fecha futura.");
        }
    }
}
