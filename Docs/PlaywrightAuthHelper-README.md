# PlaywrightAuthHelper - 13CABS Authentication Guide

## Overview

The `PlaywrightAuthHelper` class provides comprehensive authentication functionality for the 13CABS web application. It handles the complete authentication flow by navigating to the home page, clicking login, filling credentials, and saving the authentication state for subsequent API calls.

## Key Features

- **Smart Authentication Flow**: Navigates to home page → clicks login → fills credentials → saves state
- **Token Management**: Extracts JWT tokens from storage state and manages token expiration
- **API Integration**: Creates authenticated API contexts for making REST API calls
- **Browser Automation**: Creates authenticated browser contexts for UI automation
- **Storage State Management**: Validates and manages authentication storage states
- **Error Handling**: Comprehensive error handling with screenshots for debugging

## URL Configuration

The helper is configured to work with:
- **Base URL**: `https://app-ui-container-staging-estau.azurewebsites.net/13CABS`
- **Home URL**: `https://app-ui-container-staging-estau.azurewebsites.net/13CABS/home`

## Main Methods

### 1. AuthenticateAndSaveStorageStateAsync

Performs the complete authentication flow and saves the state.

```csharp
var jwtToken = await PlaywrightAuthHelper.AuthenticateAndSaveStorageStateAsync(
    storageStatePath: "../my-auth-state.json",
    headless: false, // Set to true for CI/CD
    username: "optional-username", // Uses .env if not provided
    password: "optional-password"  // Uses .env if not provided
);
```

**Process:**
1. Navigates to the home page
2. Looks for and clicks the login button
3. Fills in username and password
4. Waits for authentication to complete
5. Saves storage state to file
6. Extracts and returns JWT token

### 2. GetValidTokenAsync

Smart token management - gets existing valid token or creates new one.

```csharp
var validToken = await PlaywrightAuthHelper.GetValidTokenAsync(
    storageStatePath: "../my-auth-state.json",
    headless: true
);
```

**Features:**
- Checks if existing storage state is valid and recent
- Automatically re-authenticates if token is expired
- Returns valid JWT token ready for API calls

### 3. CreateAuthenticatedApiContextAsync

Creates an authenticated API request context for making API calls.

```csharp
using var playwright = await Playwright.CreateAsync();
var apiContext = await PlaywrightAuthHelper.CreateAuthenticatedApiContextAsync(
    playwright,
    baseUrl: "https://app-ui-container-staging-estau.azurewebsites.net/13CABS",
    storageStatePath: "../my-auth-state.json"
);

// Make authenticated API calls
var response = await apiContext.GetAsync("/api/v1/vic/some-endpoint");
```

### 4. CreateAuthenticatedContextAsync

Creates an authenticated browser context for UI automation.

```csharp
var browserContext = await PlaywrightAuthHelper.CreateAuthenticatedContextAsync(
    storageStatePath: "../my-auth-state.json"
);

var page = await browserContext.NewPageAsync();
await page.GotoAsync("https://app-ui-container-staging-estau.azurewebsites.net/13CABS/dashboard");
```

### 5. ExtractBearerTokenFromStorageState

Extracts JWT token from saved storage state file.

```csharp
var token = PlaywrightAuthHelper.ExtractBearerTokenFromStorageState("../my-auth-state.json");
```

### 6. IsStorageStateValid

Checks if storage state file exists and is recent enough.

```csharp
var isValid = PlaywrightAuthHelper.IsStorageStateValid("../my-auth-state.json");
```

## Usage Examples

### Basic Authentication

```csharp
// Authenticate and save state
var token = await PlaywrightAuthHelper.AuthenticateAndSaveStorageStateAsync(
    storageStatePath: "../auth-state.json",
    headless: true
);
Console.WriteLine($"Token: {token}");
```

### API Calls with Authentication

```csharp
using var playwright = await Playwright.CreateAsync();

// Create authenticated API context
var apiContext = await PlaywrightAuthHelper.CreateAuthenticatedApiContextAsync(
    playwright,
    baseUrl: "https://app-ui-container-staging-estau.azurewebsites.net/13CABS",
    storageStatePath: "../auth-state.json"
);

// Make API calls
var fareEstimate = await RestApiTestHelper.GetFareEstimateAsync(
    apiContext, googleTripId, fromLocation, toLocation);

await apiContext.DisposeAsync();
```

### Complete Booking Workflow

```csharp
// Step 1: Get valid token
var token = await PlaywrightAuthHelper.GetValidTokenAsync("../auth-state.json");

// Step 2: Create API context
var apiContext = await PlaywrightAuthHelper.CreateAuthenticatedApiContextAsync(
    playwright, baseUrl, "../auth-state.json");

// Step 3: Get fare estimate
var fareEstimate = await RestApiTestHelper.GetFareEstimateAsync(
    apiContext, tripId, fromLocation, toLocation);

// Step 4: Create booking
var booking = await RestApiTestHelper.CreateBookingAsync(
    apiContext, tripId, fromLocation, toLocation, paymentCardId, fareEstimate);

Console.WriteLine($"Booking created: {booking.BookingId}");
```

## Configuration

### Environment Variables

The helper uses these environment variables from your `.env` file:
- `13CABS_USERNAME_`: Username for authentication
- `13CABS_PASSWORD`: Password for authentication

### Storage State Management

- **Default Path**: `../auth-storage-state-13cabs.json`
- **Expiration**: Storage states are considered valid for 115 minutes (1h 55m)
- **Auto-refresh**: Automatically re-authenticates when storage state expires

## Error Handling

The helper includes comprehensive error handling:

- **Screenshots**: Automatically takes screenshots on authentication failures
- **Timeout Handling**: Graceful handling of page load and element timeouts
- **Multiple Selectors**: Tries multiple selectors to find login elements
- **Validation**: Validates storage state and token extraction

## Integration with Existing Tests

The helper integrates seamlessly with existing test infrastructure:

```csharp
[Test]
public async Task Test_AuthenticatedApiCall()
{
    // Use the helper in your existing tests
    var apiContext = await PlaywrightAuthHelper.CreateAuthenticatedApiContextAsync(
        Playwright, baseUrl, storageStatePath);
    
    // Make API calls using existing helpers
    var result = await RestApiTestHelper.GetFareEstimateAsync(
        apiContext, tripId, fromLocation, toLocation);
    
    result.Should().NotBeNull();
}
```

## Best Practices

1. **Use headless mode** in CI/CD environments
2. **Store authentication state** in a secure location
3. **Validate storage state** before making API calls
4. **Handle token expiration** gracefully
5. **Use smart token management** to avoid unnecessary re-authentication
6. **Dispose API contexts** properly to prevent resource leaks

## Troubleshooting

### Common Issues

1. **Login button not found**: The helper tries multiple selectors, but you may need to add more specific selectors for your environment.

2. **Authentication timeout**: Increase timeout values or check network connectivity.

3. **Token extraction fails**: Verify that the storage state file contains the expected `authToken` structure.

4. **Storage state invalid**: Check file permissions and ensure the file isn't corrupted.

### Debug Mode

Set `headless: false` to see the browser automation in action:

```csharp
var token = await PlaywrightAuthHelper.AuthenticateAndSaveStorageStateAsync(
    headless: false // Browser will be visible for debugging
);
```

## File Structure

```
Utils/
├── PlaywrightAuthHelper.cs          # Main authentication helper
Tests/
├── PlaywrightAuth13CabsTests.cs     # Comprehensive test suite
Examples/
├── PlaywrightAuthUsageExamples.cs   # Usage examples
Docs/
├── PlaywrightAuthHelper-README.md   # This documentation
```

## Dependencies

- Microsoft.Playwright
- Microsoft.Playwright.NUnit
- NUnit.Framework
- FluentAssertions
- System.Text.Json

## Version History

- **v1.0**: Initial implementation with basic authentication
- **v2.0**: Added smart token management and API integration
- **v3.0**: Enhanced with home page navigation and comprehensive error handling
