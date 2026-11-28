# Banking Management System Using Inheritance

![.NET](https://img.shields.io/badge/.NET-7.0-512BD4?logo=.net&logoColor=white)
![Language](https://img.shields.io/badge/Language-C%23-239120?logo=c-sharp&logoColor=white)
![Type](https://img.shields.io/badge/Project-Console%20Application-blue)

A console-based C# application developed as part of the **HCLTech .NET Training Program**. The project demonstrates object-oriented programming concepts by modeling bank and savings accounts with inheritance, method overriding, static methods, private methods, and runtime polymorphism.

## Table of Contents

- [Features](#features)
- [Concepts Demonstrated](#concepts-demonstrated)
- [Project Structure](#project-structure)
- [Requirements](#requirements)
- [Getting Started](#getting-started)
- [Running the Application](#running-the-application)
- [Example Output](#example-output)
- [Learning Outcomes](#learning-outcomes)
- [Contributing](#contributing)
- [License](#license)

## Features

- Bank account creation with a balance and account number
- Savings account creation through inheritance
- Interest calculation for regular and savings accounts
- Bank policy display
- Account number display
- Service charge demonstration
- Runtime polymorphism using a base-class reference

## Concepts Demonstrated

- **Inheritance:** `savingaccount` inherits from `bankaccount`
- **Method overriding:** `calculateinterest()` uses a virtual method and override
- **Method hiding:** `bankpolicy()` is separately defined in the derived class
- **Runtime polymorphism:** A base-class reference invokes the derived implementation
- **Encapsulation:** Private service-charge logic is exposed through a public wrapper
- **Static methods:** Bank policy methods are called on account types
- **Constructors:** Derived and base constructors initialize account data
- **Protected members:** `balance` and `accountno` are accessible to derived classes

## Project Structure

```text
.
|-- Program.cs
|-- bankaccount.cs
|-- savingaccount.cs
|-- Bankingmanagement_systemusing_Inheritance.csproj
`-- README.md
```

| File | Purpose |
|---|---|
| `Program.cs` | Console entry point and demonstration scenarios |
| `bankaccount.cs` | Base account class with balance, account number, interest, policy, and service charge |
| `savingaccount.cs` | Derived savings account with a higher interest rate and account-specific behavior |
| `.csproj` | .NET 7 console application configuration |

## Requirements

- [.NET 7 SDK](https://dotnet.microsoft.com/download/dotnet/7.0) or later
- A C#-compatible IDE, such as:
  - Visual Studio 2022
  - Visual Studio Code
  - JetBrains Rider

## Getting Started

Clone the repository and enter the project directory:

```bash
git clone <repository-url>
cd <repository-folder>
```

Restore and build the project:

```bash
dotnet restore
dotnet build
```

## Running the Application

Run the console application from the project directory:

```bash
dotnet run
```

You can also open `Bankingmanagement_systemusing_Inheritance.csproj` in your IDE and start the project.

## Example Output

The application creates a regular account with a balance of `10000` and a savings account with a balance of `2000`, then demonstrates the available behaviors:

```text
1. BankAccount Interest
Bank Account Interest: 400

2. BankAccount Policy
Bank policy:maintain minimum balance

3. Bank Account Number
AccountNumber: BA101

4. Bank Account Service Charge
Bank service charge :100

5. Saving Account Interest
Saving Account Interest: 120

6. Saving Account Policy
Saving Account Policy: Maintain minimum balance.

7. Savings Account Number
AccountNumber: SA202

8. Savings Service Charge
Saving Account Service Charge: 100

9. Parent Service Charge
Bank service charge :100

10. Runtime Polymorphism
Saving Account Interest: 120
```

Interest is calculated at **4%** for a regular bank account and **6%** for a savings account.

## Learning Outcomes

After studying this project, you should be able to understand:

- How derived classes reuse base-class functionality
- The difference between overriding and hiding methods
- How virtual methods enable runtime polymorphism
- How access modifiers control member visibility
- How to structure a small object-oriented C# console application

## Contributing

Contributions and improvements are welcome.

1. Fork the repository.
2. Create a feature branch.
3. Commit your changes.
4. Push the branch.
5. Open a pull request.

## License

This project is provided for educational and training purposes.
