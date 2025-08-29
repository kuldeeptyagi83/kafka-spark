using NUnit.Framework;
using MTIDriverAppTestAutomation.Pages;
using MTIDriverAppTestAutomation.Utils;
using MTIDriverAppTestAutomation.API;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using DispatchSoapApiClient.Models;
using DispatchSoapApiClient.Tests;
using DispatchSoapApiClient.Utils;
using FluentAssertions;

namespace MTIDriverAppTestAutomation.Tests
{
    /// <summary>
    /// Integrated test class that combines API booking creation with UI job assignment verification
    /// </summary>
    [TestFixture]
    public class DispatchBookingIntoTabTests : BaseTest
    {
        private static readonly ILogger<DispatchBookingIntoTabTests> Logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<DispatchBookingIntoTabTests>();

        private string _baseUrl;
        private string _username;
        private string _password;
        private string? _authToken;
        private IAPIRequestContext? _apiContext;
        private BookingServiceDispatch? _bookingService;

        [OneTimeSetUp]
        public async Task IntegratedOneTimeSetUp()
        {
            // Call base class setup first to initialize mobile app components
            base.GlobalAppSetup();

            // Load configuration for API tests
            EnvironmentConfigManager.LoadEnvironmentVariables();
            _baseUrl = EnvironmentConfigManager.GetSoapApiBaseUrl();
            _username = EnvironmentConfigManager.GetSoapApiUsername();
            _password = EnvironmentConfigManager.GetSoapApiPassword();

            // Initialize API context and authenticate
            var playwright = await Playwright.CreateAsync();
            _apiContext = await playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
            {
                BaseURL = _baseUrl,
                IgnoreHTTPSErrors = true
            });

            _authToken = await SoapApiTestHelper.AuthenticateAsync(_apiContext, _baseUrl, _username, _password);

            // Initialize BookingService with authenticated context
            _bookingService = new BookingServiceDispatch(_apiContext, _authToken);

            Logger.LogInformation("Integrated test setup completed - both UI and API components initialized");
        }

        [OneTimeTearDown]
        public async Task IntegratedOneTimeTearDown()
        {
            // Log all booking IDs created during test execution
            BookingTracker.LogAllBookingIds();

            if (_apiContext != null)
            {
                await _apiContext.DisposeAsync();
            }

            // Call base class teardown
            // base.TearDown();
        }

        /// <summary>
        /// Integrated test that creates a booking via API and then verifies job assignment in the driver app
        /// This test runs VerifyJobAssignment as a precondition before creating the assigned vehicle booking
        /// </summary>
        [Test]
        [Category("IntegrationMobileAPI")]
        [Category("AssignedVehicle")]
        [Category("JobAssignment")]
        [Description("Creates an assigned vehicle booking via API after verifying job assignment functionality in the driver app")]
        public async Task Test_IntegratedAssignedVehicleBooking_WithJobAssignmentPrecondition()
        {
            Logger.LogInformation("Starting integrated test: Job Assignment verification followed by Assigned Vehicle booking creation");
            // STEP 2: Run VerifyJobAssignment 
            Logger.LogInformation("STEP 2: Running VerifyJobAssignment ");
            VerifyJobAssignmentPrecondition();
            await Task.Delay(5000); // wait for 5 seconds before creating booking
            await CreateAssignedVehicleBooking();

            // STEP 1: Create booking with assigned vehicle envelope via API as precondition
            Logger.LogInformation("STEP 1: Creating assigned vehicle booking via API as precondition");

            // MyTripsPage.ClickGoOnDutyButton();
            await Task.Delay(10000); // wait for 10 seconds
            // MyTripsPage.ClickAcknowledgeButton(); // / Area plot not available

            await Task.Delay(5000); // wait for 7 seconds

            // HomePage.CheckVehicleIsDisplayed();

            await Task.Delay(2000); // wait for 2 seconds
            MyTripsPage.ClickAssignedBookingButton1();


            Logger.LogInformation("Integrated test completed successfully");
            await Task.Delay(10000); // wait for 10 seconds to observe the assigned booking details
        }

        /// <summary>
        /// Example test demonstrating how to use the reusable ConditionBooking function
        /// </summary>
        [Test]
        [Category("IntegrationMobileAPI")]
        [Category("ConditionBooking")]
        [Category("Example")]
        [Description("Example test showing how to create a condition booking and interact with the driver app")]
        public async Task Test_IntegratedConditionBooking_Example()
        {
            Logger.LogInformation("Starting integrated condition booking test");

            // Setup preconditions
            VerifyJobAssignmentPrecondition();
            await Task.Delay(3000);

            // Create condition booking using reusable function
            string bookingId = await CreateConditionBooking();
            Logger.LogInformation("Created condition booking with ID: {BookingId}", bookingId);

            // Add UI interactions here as needed
            await Task.Delay(5000);

            Logger.LogInformation("Condition booking test completed successfully");
        }

        /// <summary>
        /// Example test demonstrating how to use the reusable FixedPriceBooking function
        /// </summary>
        [Test]
        [Category("IntegrationMobileAPI")]
        [Category("FixedPrice")]
        [Category("Example")]
        [Description("Example test showing how to create a fixed price booking and interact with the driver app")]
        public async Task Test_IntegratedFixedPriceBooking_Example()
        {
            Logger.LogInformation("Starting integrated fixed price booking test");

            // Setup preconditions
            VerifyJobAssignmentPrecondition();
            await Task.Delay(3000);

            // Create fixed price booking using reusable function
            string bookingId = await CreateFixedPriceBooking();
            Logger.LogInformation("Created fixed price booking with ID: {BookingId}", bookingId);

            // Add UI interactions here as needed
            await Task.Delay(5000);

            Logger.LogInformation("Fixed price booking test completed successfully");
        }

        /// <summary>
        /// Example test demonstrating how to use the generic CreateBookingByType function
        /// </summary>
        [Test]
        [Category("IntegrationMobileAPI")]
        [Category("Generic")]
        [Category("Example")]
        [Description("Example test showing how to create different booking types using the generic function")]
        public async Task Test_IntegratedGenericBooking_Example()
        {
            Logger.LogInformation("Starting integrated generic booking test");

            // Setup preconditions
            VerifyJobAssignmentPrecondition();
            await Task.Delay(3000);

            // Create different booking types using the generic function
            string requestedDriverBookingId = await CreateBookingByType("RequestedDriver", "Generic Test Customer 1", "+61-123-456-701");
            Logger.LogInformation("Created RequestedDriver booking with ID: {BookingId}", requestedDriverBookingId);

            await Task.Delay(2000);

            string coverJobBookingId = await CreateBookingByType("CoverJob", "Generic Test Customer 2", "+61-123-456-702");
            Logger.LogInformation("Created CoverJob booking with ID: {BookingId}", coverJobBookingId);

            await Task.Delay(2000);

            string advancedBookingId = await CreateBookingByType("AdvancedBooking", "Generic Test Customer 3", "+61-123-456-703");
            Logger.LogInformation("Created AdvancedBooking booking with ID: {BookingId}", advancedBookingId);

            // Add UI interactions here as needed
            await Task.Delay(5000);

            Logger.LogInformation("Generic booking test completed successfully");
        }

        /// <summary>
        /// Runs the job assignment verification as a precondition
        /// This is extracted from DispatchBookingJobsTests.VerifyJobAssignment()
        /// </summary>
        private void VerifyJobAssignmentPrecondition()
        {
            Logger.LogInformation("Starting job assignment verification precondition");

            // Accept disclaimer
            DisclaimerAndConditionScreen.ClickDisclaimerAcceptButton();

            // Login with default credentials from config
            var homePage = LoginPage.LoginWithDefaultCredentials();
            Assert.That(homePage.IsHomePageDisplayed(), Is.True, "Home page should be displayed after login");
            // DevicePage.ClickBackButton(); // if present 

            // Logger.LogInformation("Job assignment verification precondition completed successfully");
        }

        /// <summary>
        /// Creates an assigned vehicle booking via API using the shared BookingService
        /// </summary>
        private async Task<string> CreateAssignedVehicleBooking()
        {
            Assert.That(_bookingService, Is.Not.Null, "BookingService should be initialized");
            string bookingId = await _bookingService!.CreateAssignedVehicleBooking("Integrated Test Customer", "+61-123-456-999");
            
            // Track the booking ID for summary logging
            BookingTracker.TrackBookingId(TestContext.CurrentContext.Test.Name, "AssignedVehicle", bookingId);
            
            return bookingId;
        }

        /// <summary>
        /// Creates a condition booking via API using the shared BookingService
        /// </summary>
        private async Task<string> CreateConditionBooking()
        {
            Assert.That(_bookingService, Is.Not.Null, "BookingService should be initialized");
            string bookingId = await _bookingService!.CreateConditionBooking();
            
            // Track the booking ID for summary logging
            BookingTracker.TrackBookingId(TestContext.CurrentContext.Test.Name, "ConditionBooking", bookingId);
            
            return bookingId;
        }

        /// <summary>
        /// Creates a fixed price booking via API using the shared BookingService
        /// </summary>
        private async Task<string> CreateFixedPriceBooking()
        {
            Assert.That(_bookingService, Is.Not.Null, "BookingService should be initialized");
            string bookingId = await _bookingService!.CreateFixedPriceBooking();
            
            // Track the booking ID for summary logging
            BookingTracker.TrackBookingId(TestContext.CurrentContext.Test.Name, "FixedPrice", bookingId);
            
            return bookingId;
        }

        /// <summary>
        /// Creates a requested driver booking via API using the shared BookingService
        /// </summary>
        private async Task<string> CreateRequestedDriverBooking()
        {
            Assert.That(_bookingService, Is.Not.Null, "BookingService should be initialized");
            string bookingId = await _bookingService!.CreateRequestedDriverBooking();
            
            // Track the booking ID for summary logging
            BookingTracker.TrackBookingId(TestContext.CurrentContext.Test.Name, "RequestedDriver", bookingId);
            
            return bookingId;
        }

        /// <summary>
        /// Creates a cover job booking via API using the shared BookingService
        /// </summary>
        private async Task<string> CreateCoverJobBooking()
        {
            Assert.That(_bookingService, Is.Not.Null, "BookingService should be initialized");
            string bookingId = await _bookingService!.CreateCoverJobBooking();
            
            // Track the booking ID for summary logging
            BookingTracker.TrackBookingId(TestContext.CurrentContext.Test.Name, "CoverJob", bookingId);
            
            return bookingId;
        }

        /// <summary>
        /// Creates an advanced booking via API using the shared BookingService
        /// </summary>
        private async Task<string> CreateAdvancedBooking()
        {
            Assert.That(_bookingService, Is.Not.Null, "BookingService should be initialized");
            string bookingId = await _bookingService!.CreateAdvancedBooking();
            
            // Track the booking ID for summary logging
            BookingTracker.TrackBookingId(TestContext.CurrentContext.Test.Name, "AdvancedBooking", bookingId);
            
            return bookingId;
        }

        /// <summary>
        /// Generic method to create any type of booking via API using the shared BookingService
        /// </summary>
        /// <param name="bookingType">Type of booking to create</param>
        /// <param name="customerName">Customer name for the booking</param>
        /// <param name="phoneNumber">Phone number for the booking</param>
        /// <returns>The booking ID of the created booking</returns>
        private async Task<string> CreateBookingByType(string bookingType, string customerName, string phoneNumber)
        {
            Assert.That(_bookingService, Is.Not.Null, "BookingService should be initialized");
            string bookingId = await _bookingService!.CreateBookingByType(bookingType, customerName, phoneNumber);
            
            // Track the booking ID for summary logging
            BookingTracker.TrackBookingId(TestContext.CurrentContext.Test.Name, bookingType, bookingId);
            
            return bookingId;
        }
    }
}
