namespace Videoteket;
using Backend;
using System;

public class CustomerUI
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerUI(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }
    public void ShowMenu()
    {
        Console.WriteLine("1. Add Customer");
        Console.WriteLine("2. Search Customer by Email");
        Console.WriteLine("3. Delete Customer by Email");
        Console.WriteLine("4. Update Customer");
        Console.WriteLine("5. Exit");
        Console.Write("Select an option: ");
        int option = int.Parse(Console.ReadLine() ?? "0");
        HandleMenuOption(option);
        ShowMenu();
    }
    public void HandleMenuOption(int option)
    {
        switch (option)
        {
            case 1:
                AddCustomer();
                break;
            case 2:
                SearchCustomer();
                break;
            case 3:
                // Delete Customer by Email logic here
                DeleteCustomer();
                break;
            case 4:
                UpdateCustomer();
                break;
            case 5:
                Environment.Exit(0);
                break;
            default:
                Console.WriteLine("Invalid option. Please try again.");
                break;
        }
    }

    private void UpdateCustomer()
    {
        Console.Write("Enter Email of the customer to update: ");
        string updateEmail = Console.ReadLine();
        var existingCustomer = _customerRepository.GetByEmail(updateEmail);
        if (existingCustomer != null)
        {
            int customerId = existingCustomer.Id;
            Console.Write("Enter New Name: ");
            string newName = Console.ReadLine();
            Console.Write("Enter New Email: ");
            string newEmail = Console.ReadLine();
            Console.Write("Enter New Phone Number: ");
            string newPhoneNumber = Console.ReadLine();
            Console.Write("Enter New Address: ");
            string newAddress = Console.ReadLine();
            _customerRepository.Update(new Customer { Id = customerId, Name = newName, Email = newEmail, Phone = newPhoneNumber, Address = newAddress });
            Console.WriteLine("Customer updated successfully.");
        }
        else
        {
            Console.WriteLine("Customer not found.");
        }
    }

    private void DeleteCustomer()
    {
        Console.Write("Enter Email: ");
        string deleteEmail = Console.ReadLine() ?? string.Empty;
        var customerToDelete = _customerRepository.GetByEmail(deleteEmail);
        if (customerToDelete != null)
        {
            _customerRepository.Delete(customerToDelete);
            Console.WriteLine("Customer deleted successfully.");
        }
        else
        {
            Console.WriteLine("Customer not found.");
        }
    }

    private Customer SearchCustomer()
    {
        Console.Write("Enter Email: ");
        string searchEmail = Console.ReadLine();
        var customer = _customerRepository.GetByEmail(searchEmail);
        if (customer != null)
        {
            Console.WriteLine($"Name: {customer.Name}");
            Console.WriteLine($"Email: {customer.Email}");
            Console.WriteLine($"Phone Number: {customer.Phone}");
            Console.WriteLine($"Address: {customer.Address}");
        }
        else
        {
            Console.WriteLine("Customer not found.");
        }
        return customer;
    }

    private void AddCustomer()
    {
        Customer customer = new Customer();
        Console.Write("Enter Name: ");
        string name = Console.ReadLine();
        customer.Name = name;
        Console.Write("Enter Email: ");
        string email = Console.ReadLine();
        customer.Email = email;
        Console.Write("Enter Phone Number: ");
        string phoneNumber = Console.ReadLine();
        customer.Phone = phoneNumber;
        Console.Write("Enter Address: ");
        string address = Console.ReadLine();
        customer.Address = address;
        _customerRepository.Add(customer);
    }
}