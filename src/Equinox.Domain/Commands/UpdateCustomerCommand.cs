using System;
using Equinox.Domain.Commands.Validations;

namespace Equinox.Domain.Commands
{
    public class UpdateCustomerCommand : CustomerCommand
    {
        public UpdateCustomerCommand(Guid id, string name, string email, DateTime birthDate, bool active)
        {
            Id = id;
            Name = name;
            Email = email;
            BirthDate = birthDate;
            Active = active;
        }

        public override bool IsValid()
        {
            ValidationResult = new UpdateCustomerCommandValidation().Validate(this);
            return ValidationResult.IsValid;
        }
    }
}