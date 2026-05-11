using System;
using System.Collections.Generic;

class Program
{
    static Dictionary<string, User> users = new Dictionary<string, User>();

    static bool isAuthorized = false;
    static User currentUser = null;

    static void Main()
    {
        while (true)
        {
            if (!isAuthorized)
            {
                ShowGuestMenu();
            }
            else
            {
                ShowUserMenu();
            }
        }
    }
    static void ShowGuestMenu()
    {
        Console.WriteLine("\n=== MAIN MENU ===");
        Console.WriteLine("1 - Register");
        Console.WriteLine("2 - Login");
        Console.WriteLine("3 - Exit");

        Console.Write("Choose: ");
        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                Register();
                break;

            case "2":
                Login();
                break;

            case "3":
                Environment.Exit(0);
                break;

            default:
                Console.WriteLine("Wrong choice!");
                break;
        }
    }
    static void ShowUserMenu()
    {
        Console.WriteLine($"\n=== USER MENU ({currentUser.Login}) ===");
        Console.WriteLine("1 - Personal cabinet");
        Console.WriteLine("2 - Change password");
        Console.WriteLine("3 - Edit personal data");
        Console.WriteLine("4 - Logout");

        Console.Write("Choose: ");
        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                ShowCabinet();
                break;

            case "2":
                ChangePassword();
                break;

            case "3":
                EditData();
                break;

            case "4":
                Logout();
                break;

            default:
                Console.WriteLine("Wrong choice!");
                break;
        }
    }
    static void Register()
    {
        Console.Write("Login: ");
        string login = Console.ReadLine();

        if (users.ContainsKey(login))
        {
            Console.WriteLine("User already exists!");
            return;
        }

        Console.Write("Password: ");
        string password = Console.ReadLine();

        Console.Write("Name: ");
        string name = Console.ReadLine();

        Console.Write("Age: ");
        int age = int.Parse(Console.ReadLine());

        users.Add(login, new User
        {
            Login = login,
            Password = password,
            Name = name,
            Age = age
        });

        Console.WriteLine("Registration successful!");
    }
    static void Login()
    {
        Console.Write("Login: ");
        string login = Console.ReadLine();

        Console.Write("Password: ");
        string password = Console.ReadLine();

        if (users.ContainsKey(login) &&
            users[login].Password == password)
        {
            isAuthorized = true;
            currentUser = users[login];

            Console.WriteLine("Authorization successful!");
        }
        else
        {
            Console.WriteLine("Wrong login or password!");
        }
    }
    static void ShowCabinet()
    {
        Console.WriteLine("\n=== PERSONAL DATA ===");
        Console.WriteLine($"Login: {currentUser.Login}");
        Console.WriteLine($"Name: {currentUser.Name}");
        Console.WriteLine($"Age: {currentUser.Age}");
    }
    static void ChangePassword()
    {
        Console.Write("Enter old password: ");
        string oldPassword = Console.ReadLine();

        if (oldPassword != currentUser.Password)
        {
            Console.WriteLine("Wrong password!");
            return;
        }

        Console.Write("Enter new password: ");
        string newPassword = Console.ReadLine();

        currentUser.Password = newPassword;

        Console.WriteLine("Password changed successfully!");
    }
    static void EditData()
    {
        Console.Write("New name: ");
        currentUser.Name = Console.ReadLine();

        Console.Write("New age: ");
        currentUser.Age = int.Parse(Console.ReadLine());

        Console.WriteLine("Data updated!");
    }
    static void Logout()
    {
        isAuthorized = false;
        currentUser = null;

        Console.WriteLine("Logged out!");
    }
}
class User
{
    public string Login { get; set; }
    public string Password { get; set; }

    public string Name { get; set; }

    public int Age { get; set; }
}
