using Domain.Common.Base;
using Domain.Common.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Customers
{
    public class Customer : Entity
    {
        public string Name { get; private set; }
        public Email Email { get; private set; }

        private Customer(Guid id, string name, Email email) : base(id)
        {
            this.Name = name;
            this.Email = email;
        }

        public static Customer Create(string name, Email email)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required");

            return new Customer(Guid.NewGuid(), name, email);
        }

        public void UpdateEmail(Email email)
        {
            Email = email;
        }
    }
}
