using System;
using NetDevPack.Messaging;

namespace Equinox.Domain.Events
{
    public class CustomerRegisteredEvent : Event
    {
        public CustomerRegisteredEvent(Guid id, string name, string email, DateTime birthDate, bool active)
        {
            Id = id;
            Name = name;
            Email = email;
            BirthDate = birthDate;
            Active = active;
            AggregateId = id;
        }
        public Guid Id { get; set; }

        public string Name { get; private set; }

        public string Email { get; private set; }

        public DateTime BirthDate { get; private set; }

        public bool Active { get; private set; }
    }
}