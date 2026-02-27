# Channels Frontend Web Tests

A C# Selenium test automation framework using Reqnroll (SpecFlow) for behavior-driven development (BDD).

## Features

- **Selenium WebDriver**: Cross-browser automation testing
- **Reqnroll (SpecFlow)**: BDD test scenarios with Gherkin syntax
- **Multiple User Configuration**: Support for different test users via appsettings
- **2FA Code Generation**: TOTP (Time-based One-Time Password) generator
- **Login Automation**: Complete login flow with 2FA support
- **Page Object Model**: Structured page interactions using specific element IDs
- **Configuration-Driven**: Easy switching between test environments

## Project Structure

```
├── Configuration/
│   └── ConfigurationHelper.cs      # Configuration management
├── Features/
│   └── Login.feature              # BDD test scenarios
├── PageObjects/
│   └── LoginPage.cs               # Page object with specific element IDs
├── StepDefinitions/
│   └── LoginStepDefinitions.cs    # Step implementations
├── Utilities/
│   ├── TwoFactorAuthGenerator.cs  # 2FA TOTP code generator
│   └── WebDriverManager.cs       # WebDriver lifecycle management
├── appsettings.json               # User configurations and settings
└── TestContext.cs                 # Global test setup
```

## Configuration

### User Configuration (appsettings.json)

The project supports multiple test users with different credentials and 2FA secrets:

```json
{
  "TestSettings": {
    "BaseUrl": "https://your-application-url.com",
    "BrowserType": "Chrome",
    "ImplicitWait": 10,
    "PageLoadTimeout": 30,
    "ElementTimeout": 10
  },
  "Users": {
    "TestUser1": {
      "Username": "testuser1@example.com",
      "Password": "password123",
      "TwoFactorSecret": "JBSWY3DPEHPK3PXP",
      "DisplayName": "Test User 1"
    }
  }
}
```

### Page Object Elements

The LoginPage uses specific element IDs as requested:

- **Email Field**: `lp_login-email`
- **Next Button**: `lp_next`
- **Password Field**: `password`
- **Login Button**: `login-button`
- **2FA Field**: `two-factor-code`
- **Verify Button**: `verify-button`

## Usage

### Running Tests

Build the project:
```bash
dotnet build
```

Run all tests:
```bash
dotnet test
```

Run specific scenarios:
```bash
dotnet test --filter "TestCategory=login"
```

### Adding New Users

1. Add user configuration to `appsettings.json`
2. Include username, password, and 2FA secret
3. Use the user key in test scenarios

### 2FA Code Generation

The framework automatically generates TOTP codes using the configured secrets:

```csharp
string totpCode = TwoFactorAuthGenerator.GenerateTotpCode(user.TwoFactorSecret);
```

## Test Scenarios

### Basic Login Test

```gherkin
Scenario Outline: Successful login with valid credentials and 2FA
    When I log in as "<userType>" user
    Then I should be successfully logged in
    And I should see the dashboard

    Examples:
        | userType  |
        | TestUser1 |
        | TestUser2 |
```

## Dependencies

- **Microsoft.NET.Test.Sdk**: Test framework
- **Reqnroll**: BDD framework
- **MSTest**: Test runner
- **Selenium.WebDriver**: Browser automation
- **Selenium.WebDriver.ChromeDriver**: Chrome browser driver
- **Microsoft.Extensions.Configuration**: Configuration management
- **Otp.NET**: TOTP code generation

## Browser Support

- Chrome (primary - updated for version 141+)
- Firefox
- Edge

The framework automatically manages ChromeDriver compatibility with your installed Chrome version.

## Development

### Adding New Page Objects

1. Create new page class in `PageObjects/` folder
2. Define element locators using specific IDs
3. Implement page actions and validations

### Adding New Tests

1. Create feature file in `Features/` folder
2. Write scenarios in Gherkin syntax
3. Implement step definitions in `StepDefinitions/` folder

## Troubleshooting

### ChromeDriver Version Issues

If you encounter ChromeDriver version mismatches:
1. Check your Chrome browser version
2. Update the ChromeDriver package version in the `.csproj` file
3. Run `dotnet restore` to update dependencies

### Element Not Found

If tests fail due to element location issues:
1. Verify the element IDs match your application
2. Update locators in `LoginPage.cs`
3. Check wait conditions and timeouts in configuration