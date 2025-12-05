using FluentValidation;
using SistemaManejoEmpleados.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaManejoEmpleados.Domain.FluentDataValidator
{
    public class CargosValidator : AbstractValidator<Cargos>
    {
        public CargosValidator()
        {
            RuleFor(x => x.Nombre)
                .NotEmpty()
                .MaximumLength(150)
                .Matches(@"^[a-zA-Z\s]+$").WithMessage("Solo se permiten letras y espacios.")
                .Must(n => !string.IsNullOrWhiteSpace(n)).WithMessage("El nombre no puede estar vacío.");

            RuleFor(x => x.Descripcion)
                .NotEmpty()
                .MaximumLength(500)
                .Must(d => !string.IsNullOrWhiteSpace(d)).WithMessage("La descripción no puede estar vacía.");

            RuleFor(x => x.SalarioBaseMin)
            .GreaterThan(0).WithMessage("El salario mínimo debe ser mayor que cero.");


            RuleFor(x => x.SalarioBaseMax)
                .GreaterThan(x => x.SalarioBaseMin)
                .WithMessage("El salario máximo debe ser mayor que el salario mínimo.");

            RuleFor(x => x.FechaCreacion)
                .NotNull()
                .Must(f => f.Date <= DateTime.Now.Date)
                    .WithMessage("La fecha de creación no puede ser una fecha futura.");
        }
    }
}
