# EnvelopeFactory.cs Fix Analysis

## Issues Identified

### Primary Issue
- **Line 170**: `connStr` variable is used but not declared
- **Line 170**: `fleetId` variable is used but not declared  
- **Line 173**: `FirstOrDefault()` method requires `System.Linq` using statement

### Root Cause Analysis
The `CreateConditionalBookingAsync` method at lines 165-196 is missing:
1. Connection string retrieval from configuration
2. Fleet ID retrieval from configuration  
3. Required using statements for LINQ operations
4. Proper error handling and validation

## Solution Design

### Required Changes

#### 1. Add Missing Using Statements
```csharp
using System.Linq;
using DispatchSoapApiClient.Utils;
```

#### 2. Fix Variable Declarations
The method should retrieve configuration values using the existing `ConfigurationHelper`:

```csharp
// Get connection string from config.yaml
string connStr = ConfigurationHelper.GetConnectionString("TestData/config.yaml", "testDatabaseDotNet");

// Get fleet ID from config.yaml  
int fleetId = ConfigurationHelper.GetFleetID("TestData/config.yaml");
```

#### 3. Add Error Handling
- Validate input parameters
- Handle configuration retrieval errors
- Handle database operation errors

#### 4. Complete Fixed Method
```csharp
public static async Task<string> CreateConditionalBookingAsync(BookingRequest bookingRequest, string authToken)
{
    // Validate input parameters
    if (bookingRequest == null)
        throw new ArgumentNullException(nameof(bookingRequest));
    
    if (string.IsNullOrWhiteSpace(authToken))
        throw new ArgumentException("Authentication token cannot be null or empty", nameof(authToken));

    try
    {
        // Get connection string and fleet ID from configuration
        string connStr = ConfigurationHelper.GetConnectionString("TestData/config.yaml", "testDatabaseDotNet");
        int fleetId = ConfigurationHelper.GetFleetID("TestData/config.yaml");

        // Fetch conditions from DB
        var standardConditions = DatabaseHelper.GetActiveConditions(connStr, fleetId);
        var extendedConditions = DatabaseHelper.GetActiveExtendedConditions(connStr, fleetId);

        var standardCondition = standardConditions.FirstOrDefault();
        var extendedCondition = extendedConditions.FirstOrDefault();

        string xmlTemplate = await File.ReadAllTextAsync("TestData/ConditionalBooking.xml");

        var filledXml = xmlTemplate
            .Replace("{authenticationToken}", authToken)
            .Replace("{ContactName}", bookingRequest.CustomerName)
            .Replace("{ContactPhoneNumber}", bookingRequest.CustomerPhone)
            .Replace("{ContactEmail}", bookingRequest.CustomerEmail)
            .Replace("{PickupCustomerName}", bookingRequest.CustomerName)
            .Replace("{PickupCustomerPhoneNumber}", bookingRequest.CustomerPhone)
            .Replace("{PickupCustomerEmail}", bookingRequest.CustomerEmail)
            .Replace("{StandardCondition}",
                standardCondition != null
                    ? $"<book:BookingCondition ID=\"{standardCondition.ID}\" Name=\"{standardCondition.Name}\"/>"
                    : string.Empty)
            .Replace("{ExtendedCondition}",
                extendedCondition != null
                    ? $"<book:BookingCondition ID=\"{extendedCondition.ID}\" Name=\"{extendedCondition.Name}\"/>"
                    : string.Empty);

        return filledXml;
    }
    catch (Exception ex)
    {
        throw new InvalidOperationException($"Failed to create conditional booking envelope: {ex.Message}", ex);
    }
}
```

## Configuration Context

The fix leverages existing infrastructure:

### From config.yaml
```yaml
connectionStrings:
  testDatabaseDotNet: "Server=auv-tcs-001;Database=System;User Id=mtdata;Password=20miles;TrustServerCertificate=true;"

Setup:
  fleetID: 2009
```

### From ConfigurationHelper.cs
- [`GetConnectionString()`](Utils/ConfigurationHelper.cs:93) method for database connection
- [`GetFleetID()`](Utils/ConfigurationHelper.cs:115) method for fleet configuration

### From DatabaseHelper.cs  
- [`GetActiveConditions()`](Utils/DatabaseHelper.cs:8) method expects `connStr` and `fleetId` parameters
- [`GetActiveExtendedConditions()`](Utils/DatabaseHelper.cs:28) method expects same parameters

## Additional Improvements

1. **Consistent Error Handling**: Added proper exception handling with meaningful messages
2. **Parameter Validation**: Added null/empty checks for input parameters  
3. **Configuration Centralization**: Uses existing configuration helpers instead of hardcoded values
4. **Code Consistency**: Follows the same pattern as other methods in the class

## Files to Modify

1. **Utils/EnvelopeFactory.cs**: Add using statements and fix the method implementation