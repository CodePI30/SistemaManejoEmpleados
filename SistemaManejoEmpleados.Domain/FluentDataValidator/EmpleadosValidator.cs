using FluentValidation;
using SistemaManejoEmpleados.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaManejoEmpleados.Domain.FluentDataValidator
{
    public class EmpleadosValidator : AbstractValidator<Empleados>
    {
        public EmpleadosValidator()
        {
            RuleFor(x => x.Nombre)
                .NotNull().WithMessage("El nombre del empleado es obligatorio.")
                .NotEmpty().WithMessage("El nombre del empleado no puede estar vacío.")
                .Matches(@"^[a-zA-ZñÑáéíóúÁÉÍÓÚ\s]+$")
                    .WithMessage("El nombre solo puede contener letras y espacios.")
                .MaximumLength(250)
                    .WithMessage("El nombre no puede exceder los 250 caracteres.");

            RuleFor(x => x.DepartamentoID)
                .NotNull().WithMessage("Debe seleccionar un departamento.")
                .GreaterThan(0).WithMessage("El departamento seleccionado no es válido.");

            RuleFor(x => x.CargoID)
                .NotNull().WithMessage("Debe seleccionar un cargo.")
                .GreaterThan(0).WithMessage("El cargo seleccionado no es válido.");

            RuleFor(x => x.FechaInicio)
                .NotNull().WithMessage("La fecha de inicio es obligatoria.")
                .Must(f => f.Date <= DateTime.Now.Date)
                    .WithMessage("La fecha de inicio no puede ser una fecha futura.");


            RuleFor(x => x.Salario)
                .NotNull().WithMessage("El salario es obligatorio.")
                .GreaterThan(0).WithMessage("El salario debe ser mayor que cero.")
                .LessThanOrEqualTo(9999999)
                    .WithMessage("El salario no puede exceder los 9,999,999.");

            RuleFor(x => x.Estado)
                .NotNull().WithMessage("El estado es obligatorio.")
                .NotEmpty().WithMessage("El estado no puede estar vacío.")
                .MaximumLength(20)
                    .WithMessage("El estado no puede exceder los 20 caracteres.")
                .Matches(@"^[a-zA-Z\s]+$")
                    .WithMessage("El estado solo puede contener letras.");
        }
    }
}
