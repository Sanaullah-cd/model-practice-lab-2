using System;
using System.Collections.Generic;
using System.Linq;

// User class with basic properties
public class User
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }

    public User(string name, string email, string role)
    {
        Name = name;
        Email = email;
        Role = role;
    }
}

// UserManager class to manage users
public class UserManager
{
    private List<User> users = new List<User>();

    // Add a new user
    public void AddUser(string name, string email, string role)
    {
        users.Add(new User(name, email, role));
        Console.WriteLine($"User {name} added successfully.");
    }

    // Remove a user by email
    public void RemoveUser(string email)
    {
        var user = users.FirstOrDefault(u => u.Email == email);
        if (user != null)
        {
            users.Remove(user);
            Console.WriteLine($"User {user.Name} removed successfully.");
        }
        else
        {
            Console.WriteLine($"User with email {email} not found.");
        }
    }

    // Update a user by email
    public void UpdateUser(string email, string newName, string newRole)
    {
        var user = users.FirstOrDefault(u => u.Email == email);
        if (user != null)
        {
            user.Name = newName;
            user.Role = newRole;
            Console.WriteLine($"User {email} updated successfully.");
        }
        else
        {
            Console.WriteLine($"User with email {email} not found.");
        }
    }

    // Display all users
    public void DisplayUsers()
    {
        Console.WriteLine("\nCurrent Users:");
        foreach (var user in users)
        {
            Console.WriteLine($"Name: {user.Name}, Email: {user.Email}, Role: {user.Role}");
        }
    }
}

// Test the system
class Program
{
    static void Main()
    {
        UserManager userManager = new UserManager();

        userManager.AddUser("Alice", "alice@example.com", "Admin");
        userManager.AddUser("Bob", "bob@example.com", "User");

        userManager.DisplayUsers();

        userManager.UpdateUser("bob@example.com", "Bobby", "Admin");
        userManager.DisplayUsers();

        userManager.RemoveUser("alice@example.com");
        userManager.DisplayUsers();
    }
}
