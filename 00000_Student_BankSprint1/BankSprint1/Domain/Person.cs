using System;

namespace BankSprint1.Domain
{
    /// <summary>
    /// Abstract base for any human actor in the banking system (Customer, Staff).
    /// Marked abstract to prevent direct instantiation – a generic "Person" has no
    /// business meaning on its own.
    /// </summary>
    public abstract class Person
    {
        // --- Private fields (Encapsulation) -----------------------------------
        private readonly string _customerNumber;
        private readonly string _name;
        private readonly string _contactDetails;

        // --- Public read-only properties --------------------------------------
        public string CustomerNumber => _customerNumber;
        public string Name => _name;
        public string ContactDetails => _contactDetails;

        /// <summary>
        /// Multiplier applied to any fee charged to this person's accounts.
        /// Regular customer = 1.0, Staff = 0.5 (50% discount).
        /// </summary>
        public abstract decimal FeeMultiplier { get; }

        /// <summary>
        /// Friendly role label, used by the GUI.
        /// </summary>
        public abstract string Role { get; }

        // --- Constructor chaining --------------------------------------------
        protected Person(string customerNumber, string name, string contactDetails)
        {
            if (string.IsNullOrWhiteSpace(customerNumber))
                throw new ArgumentException("Customer number is required.", nameof(customerNumber));
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required.", nameof(name));
            if (string.IsNullOrWhiteSpace(contactDetails))
                throw new ArgumentException("Contact details are required.", nameof(contactDetails));

            _customerNumber = customerNumber;
            _name = name;
            _contactDetails = contactDetails;
        }

        public override string ToString()
            => $"{Role}: {Name} (#{CustomerNumber}) – {ContactDetails}";
    }
}
