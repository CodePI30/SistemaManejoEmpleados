using FluentValidation;
using SistemaManejoEmpleados.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaManejoEmpleados.Domain.FluentDataValidator
{
    public class LoginViewModelValidator : AbstractValidator<LoginViewModel>
    {
        public LoginViewModelValidator()
        {
            RuleFor(x => x.Correo)
                .NotNull().WithMessage("El correo es obligatorio.")
                .NotEmpty().WithMessage("Debe ingresar un correo electrónico.")
                .EmailAddress().WithMessage("Debe ingresar un correo electrónico válido.")
                .MaximumLength(250).WithMessage("El correo no puede exceder los 250 caracteres.");

            RuleFor(x => x.Clave)
                .NotNull()
                .NotEmpty()
                .MinimumLength(6)
                .MaximumLength(100);
        }
    }
}
