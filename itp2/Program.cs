using System;
using System.IO;
using System.Linq;

// 1. CLASS (OOP Concept): A dedicated blueprint for handling all login/register logic
class AuthenticationService
{
    private string UsersDirectory = "UserAccounts";
    private string CommonPasswordsFile = "common_passwords.txt";

    // Constructor: When the service starts, make sure our storage folder exists
    public AuthenticationService()
    {
        if (!Directory.Exists(UsersDirectory))
        {
            Directory.CreateDirectory(UsersDirectory);
        }
    }

    public void RegisterNewUser()
    {
        Console.WriteLine("\n--- Register New Account ---");
        Console.Write("Enter a new username: ");
        string username = Console.ReadLine()?.Trim();

        // 2. PATH COMBINE: Safely build the file path inside the UserAccounts folder
        string filePath = Path.Combine(UsersDirectory, username + ".txt");

        // 3. UNIQUE CHECK: Does the file already exist?
        if (File.Exists(filePath))
        {
            Console.WriteLine("Error: Username already exists. Please choose a different one.");
            return;
        }

        string password = "";
        bool validPassword = false;

        // Loop until a valid password is provided
        while (!validPassword)
        {
            Console.Write("Enter a password (at least 10 characters): ");
            password = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(password) || password.Length < 10)
            {
                Console.WriteLine("Error: Password must be at least 10 characters long. Please try again.\n");
                continue;
            }

            if (IsPasswordTooCommon(password))
            {
                Console.WriteLine("Error: Password is in the list of most used passwords. Please choose a stronger one.\n");
                continue;
            }

            validPassword = true;
        }

        // 4. FILE CREATE: Save the new account
        File.WriteAllLines(filePath, new string[] { username, password });
        Console.WriteLine("Success: Account registered successfully!");
    }

    public void LoginUser()
    {
        Console.WriteLine("\n--- Login ---");
        Console.Write("Enter your username: ");
        string username = Console.ReadLine()?.Trim();

        Console.Write("Enter your password: ");
        string password = Console.ReadLine()?.Trim();

        string filePath = Path.Combine(UsersDirectory, username + ".txt");

        // Check if the user's file exists
        if (!File.Exists(filePath))
        {
            Console.WriteLine("Unsuccessful: Username does not exist. Please try again.");
            return;
        }

        // Read the stored credentials
        string[] storedData = File.ReadAllLines(filePath);

        if (storedData.Length >= 2 && password == storedData[1])
        {
            Console.WriteLine("Success: You have successfully logged in!");
        }
        else
        {
            Console.WriteLine("Unsuccessful: Incorrect password. Please try again.");
        }
    }

    // Helper method to check the external text file
    private bool IsPasswordTooCommon(string password)
    {
        if (!File.Exists(CommonPasswordsFile)) return false;

        string[] commonPasswords = File.ReadAllLines(CommonPasswordsFile);
        return commonPasswords.Contains(password, StringComparer.OrdinalIgnoreCase);
    }
}

// The Main Program just handles the UI Menu
class Program
{
    static void Main(string[] args)
    {
        // 5. OBJECT (OOP Concept): Instantiate our service
        AuthenticationService authSystem = new AuthenticationService();
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n=== Account System ===");
            Console.WriteLine("1. Register a new account");
            Console.WriteLine("2. Login to the system");
            Console.WriteLine("3. Quit");
            Console.Write("Please select an option (1-3): ");

            string choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    // Tell our object to run the registration method
                    authSystem.RegisterNewUser();
                    break;
                case "2":
                    // Tell our object to run the login method
                    authSystem.LoginUser();
                    break;
                case "3":
                    Console.WriteLine("Exiting the program. Goodbye!");
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please enter 1, 2, or 3.");
                    break;
            }
        }
    }
}
