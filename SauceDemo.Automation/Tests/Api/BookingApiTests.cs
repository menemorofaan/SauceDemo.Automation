// Import necessary namespaces
using Allure.NUnit;
using Allure.NUnit.Attributes;
using Allure.Net.Commons;
using Microsoft.Playwright;
using RestSharp;
using SauceDemo.Automation.Api.Clients.TestData;
using SauceDemo.Automation.Api.Models;
using SauceDemo.Automation.Tests.Api.Clients;
using System.Net;
using System.Text;

namespace SauceDemo.Automation.Tests.Api;

[AllureNUnit]
[AllureSuite("API Tests")]
public class BookingApiTests
{
    // Create an instance of the BookingClient class to interact with the booking API
    private readonly BookingClient _bookingClient = new();
    // Create an instance of the AuthClient class to handle authentication
    private readonly AuthClient _authClient = new();

    [Test]
    public async Task CreateBooking_ShouldReturnOk()
    {
        // Prepare the booking data using the BookingDataFactory
        var newBooking = BookingDataFactory.CreateBooking();
        // Initialize a variable to hold the response from the API
        RestResponse<BookingResponseDto>? response = null;

        // Send a POST request to create a new booking and capture the response
        await AllureApi.Step("Send POST request to create booking", async () =>
        {
            response = await _bookingClient.CreateBookingAsync(newBooking);

            // Add the response content as an attachment to the Allure report for better visibility
            if (response.Content != null)
            {
                AllureApi.AddAttachment("Response Body", "application/json", Encoding.UTF8.GetBytes(response.Content), ".json");
            }
        });

        // Perform assertions to check the status code and field values in the response
        AllureApi.Step("Check status code 200 and field values", () =>
        {
            Assert.That(response!.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data, Is.Not.Null);

            // Extract the booking response data and perform assertions on its fields
            var bookingResponse = response.Data!;
            Assert.Multiple(() =>
            {
                Assert.That(bookingResponse.BookingId, Is.GreaterThan(0));
                Assert.That(bookingResponse.Booking.Firstname, Is.EqualTo(newBooking.Firstname));
                Assert.That(bookingResponse.Booking.TotalPrice, Is.EqualTo(newBooking.TotalPrice));
            });
        });
    }

    [Test]
    public async Task GetBookingById_ShouldReturnCreatedBooking()
    {
        // Prepare the booking data using the BookingDataFactory
        var newBooking = BookingDataFactory.CreateBooking();
        // Create the booking
        var createResponse = await _bookingClient.CreateBookingAsync(newBooking);
        Assert.That(createResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var createdBookingId = createResponse.Data!.BookingId;
        // Retrieve the booking by ID
        var getResponse = await _bookingClient.GetBookingByIdAsync(createdBookingId);
        // Assert the response
        Assert.That(getResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(getResponse.Data, Is.Not.Null);
        var retrievedBooking = getResponse.Data!;
        Assert.Multiple(() =>
        {
            Assert.That(retrievedBooking.Firstname, Is.EqualTo(newBooking.Firstname));
            Assert.That(retrievedBooking.Lastname, Is.EqualTo(newBooking.Lastname));
            Assert.That(retrievedBooking.TotalPrice, Is.EqualTo(newBooking.TotalPrice));
            Assert.That(retrievedBooking.DepositPaid, Is.EqualTo(newBooking.DepositPaid));
            Assert.That(retrievedBooking.BookingDates.Checkin, Is.EqualTo(newBooking.BookingDates.Checkin));
            Assert.That(retrievedBooking.BookingDates.Checkout, Is.EqualTo(newBooking.BookingDates.Checkout));
        });
    }

    [Test]
    public async Task AuthClient_ShouldAuthenticateSuccessfully()
    {
        // Prepare the authentication request data
        var authRequest = new AuthRequestDto
        {
            Username = "admin",
            Password = "password123"
        };

        // Create an instance of the AuthClient to authenticate the user
        var authClient = new AuthClient();

        // Call the AuthenticateAsync method to send the authentication request
        var authResponse = await authClient.AuthenticateAsync(authRequest);

        // Assert the response
        Assert.That(authResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(authResponse.Data, Is.Not.Null);
        Assert.That(authResponse.Data!.Token, Is.Not.Null.And.Not.Empty);
    }

    [Test]
    public async Task UpdateBooking_ShouldReturnUpdatedData()
    {
        // Prepare the initial booking data using the BookingDataFactory
        var initialBooking = BookingDataFactory.CreateBooking("Alice", "Smith", 200);
        // Create the initial booking
        var createResponse = await _bookingClient.CreateBookingAsync(initialBooking);
        Assert.That(createResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var createdBookingId = createResponse.Data!.BookingId;
        // Prepare the updated booking data
        var updatedBooking = BookingDataFactory.CreateBooking("Bob", "Johnson", 300);
        // Authenticate to get a token for updating the booking
        var token = await _authClient.GetTokenAsync();
        // Update the booking with the new data
        var updateResponse = await _bookingClient.UpdateBookingAsync(createdBookingId, updatedBooking, token);
        Assert.That(updateResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        // Retrieve the updated booking by ID
        var getResponse = await _bookingClient.GetBookingByIdAsync(createdBookingId);
        Assert.That(getResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(getResponse.Data, Is.Not.Null);
        var retrievedUpdatedBooking = getResponse.Data!;
        // Assert that the retrieved booking matches the updated data
        Assert.Multiple(() =>
        {
            Assert.That(retrievedUpdatedBooking.Firstname, Is.EqualTo(updatedBooking.Firstname));
            Assert.That(retrievedUpdatedBooking.Lastname, Is.EqualTo(updatedBooking.Lastname));
            Assert.That(retrievedUpdatedBooking.TotalPrice, Is.EqualTo(updatedBooking.TotalPrice));
            Assert.That(retrievedUpdatedBooking.DepositPaid, Is.EqualTo(updatedBooking.DepositPaid));
            Assert.That(retrievedUpdatedBooking.BookingDates.Checkin, Is.EqualTo(updatedBooking.BookingDates.Checkin));
            Assert.That(retrievedUpdatedBooking.BookingDates.Checkout, Is.EqualTo(updatedBooking.BookingDates.Checkout));
        });
    }

    [Test]
    public async Task DeleteBooking_ShouldReturnNotFoundOnGet()
    {
        // Prepare the initial booking data using the BookingDataFactory
        var initialBooking = BookingDataFactory.CreateBooking("Alice", "Smith", 200);
        // Create the initial booking
        var createResponse = await _bookingClient.CreateBookingAsync(initialBooking);
        // Assert that the booking was created successfully
        Assert.That(createResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var createdBookingId = createResponse.Data!.BookingId;
        // Authenticate to get a token for deleting the booking
        var token = await _authClient.GetTokenAsync();
        // Delete the booking
        var deleteResponse = await _bookingClient.DeleteBookingAsync(createdBookingId, token);
        // Assert that the deletion was successful code(201)
        Assert.That(deleteResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        // Try to retrieve the deleted booking
        var getResponse = await _bookingClient.GetBookingByIdAsync(createdBookingId);
        // Assert that the booking is not found (404)
        Assert.That(getResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }
}