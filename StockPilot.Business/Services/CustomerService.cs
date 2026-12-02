using StockPilot.DataAccess.Repositories;
using StockPilot.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;

namespace StockPilot.Business.Services
{
    public class CustomerService
    {
        private readonly CustomerRepository _repository = new();

        public List<Customer> GetAllCustomers()
        {
            return _repository.GetAll();
        }

        public Customer? GetCustomerById(int customerId)
        {
            if (customerId <= 0)
                return null;

            return _repository.GetById(customerId);
        }

        public List<Customer> SearchCustomers(string? searchText)
        {
            List<Customer> customers = _repository.GetAll();

            if (string.IsNullOrWhiteSpace(searchText))
                return customers;

            string search = searchText.Trim();

            return customers
                .Where(c =>
                    c.FullName.Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase) ||

                    (c.Email?.Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase) ?? false) ||

                    (c.Phone?.Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase) ?? false))
                .ToList();
        }

        public int AddCustomer(Customer customer)
        {
            ValidateCustomer(customer);

            customer.FullName = customer.FullName.Trim();

            customer.Email = NormalizeOptional(customer.Email);
            customer.Phone = NormalizeOptional(customer.Phone);
            customer.Address = NormalizeOptional(customer.Address);

            customer.IsActive = true;

            return _repository.Add(customer);
        }

        public bool UpdateCustomer(Customer customer)
        {
            if (customer.CustomerId <= 0)
            {
                throw new ArgumentException(
                    "Please select a valid customer.");
            }

            ValidateCustomer(customer);

            Customer? existing =
                _repository.GetById(customer.CustomerId);

            if (existing == null)
            {
                throw new InvalidOperationException(
                    "Customer not found.");
            }

            customer.FullName = customer.FullName.Trim();

            customer.Email = NormalizeOptional(customer.Email);
            customer.Phone = NormalizeOptional(customer.Phone);
            customer.Address = NormalizeOptional(customer.Address);

            // Active status is managed separately.
            customer.IsActive = existing.IsActive;

            return _repository.Update(customer);
        }

        public bool ActivateCustomer(int customerId)
        {
            return SetCustomerStatus(customerId, true);
        }

        public bool DeactivateCustomer(int customerId)
        {
            return SetCustomerStatus(customerId, false);
        }

        private bool SetCustomerStatus(
            int customerId,
            bool isActive)
        {
            if (customerId <= 0)
            {
                throw new ArgumentException(
                    "Please select a valid customer.");
            }

            if (_repository.GetById(customerId) == null)
            {
                throw new InvalidOperationException(
                    "Customer not found.");
            }

            return _repository.SetActive(customerId, isActive);
        }

        private static void ValidateCustomer(Customer customer)
        {
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer));
            }

            if (string.IsNullOrWhiteSpace(customer.FullName))
            {
                throw new ArgumentException(
                    "Customer name is required.");
            }

            if (customer.FullName.Trim().Length > 150)
            {
                throw new ArgumentException(
                    "Customer name cannot exceed 150 characters.");
            }

            ValidateLength(customer.Email, 150, "Email");
            ValidateLength(customer.Phone, 30, "Phone");
            ValidateLength(customer.Address, 500, "Address");

            if (!string.IsNullOrWhiteSpace(customer.Email))
            {
                try
                {
                    MailAddress address =
                        new(customer.Email.Trim());

                    if (!string.Equals(
                        address.Address,
                        customer.Email.Trim(),
                        StringComparison.OrdinalIgnoreCase))
                    {
                        throw new FormatException();
                    }
                }
                catch (FormatException)
                {
                    throw new ArgumentException(
                        "Please enter a valid email address.");
                }
            }
        }

        private static void ValidateLength(
            string? value,
            int maxLength,
            string fieldName)
        {
            if (value?.Trim().Length > maxLength)
            {
                throw new ArgumentException(
                    $"{fieldName} cannot exceed {maxLength} characters.");
            }
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }
    }
}