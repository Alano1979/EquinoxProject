using System;
using Equinox.Domain.Commands.Validations;

namespace Equinox.Domain.Commands
{
    public class RegisterNewCustomerCommand : CustomerCommand
    {
        public RegisterNewCustomerCommand(string name, string email, DateTime birthDate, bool active)
        {
            Name = name;
            Email = email;
            BirthDate = birthDate;
            Active = active;
        }

        public override bool IsValid()
        {
            ValidationResult = new RegisterNewCustomerCommandValidation().Validate(this);
            return ValidationResult.IsValid;
        }
    }
}