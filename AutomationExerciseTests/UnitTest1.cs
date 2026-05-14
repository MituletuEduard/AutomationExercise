using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using System.Threading.Tasks;
using System;

namespace AutomationExerciseTests
{
    [Parallelizable(ParallelScope.Self)]
    [TestFixture]
    public class ECommerceTests : PageTest
    {
        private readonly string baseUrl = "https://automationexercise.com";

        [SetUp]
        public async Task Setup()
        {
            await Page.GotoAsync(baseUrl);

            // Handle the Consent banner regardless of the displayed language
            try
            {
                var consentButton = Page.Locator("button.fc-cta-consent");
                await consentButton.ClickAsync(new LocatorClickOptions { Timeout = 3000 });
                Console.WriteLine("Banner closed successfully.");
            }
            catch
            {
                Console.WriteLine("Banner did not appear.");
            }

            // Wait to ensure the page is fully loaded
            await Expect(Page.Locator("body")).ToBeVisibleAsync();
        }

        // TC 1: Register User
        [Test]
        public async Task TC01_RegisterUser()
        {
            string uniqueEmail = $"tester{System.Guid.NewGuid().ToString().Substring(0, 5)}@test.com";

            await Page.ClickAsync("a[href='/login']");
            await Expect(Page.Locator(".signup-form")).ToBeVisibleAsync();

            await Page.FillAsync("input[data-qa='signup-name']", "Test User");
            await Page.FillAsync("input[data-qa='signup-email']", uniqueEmail);
            await Page.ClickAsync("button[data-qa='signup-button']");

            await Expect(Page.Locator("text=Enter Account Information")).ToBeVisibleAsync();

            await Page.ClickAsync("#id_gender1");
            await Page.FillAsync("input[data-qa='password']", "SecurePass123!");
            await Page.FillAsync("input[data-qa='first_name']", "Test");
            await Page.FillAsync("input[data-qa='last_name']", "User");
            await Page.FillAsync("input[data-qa='address']", "123 Main St");
            await Page.SelectOptionAsync("select[data-qa='country']", "United States");
            await Page.FillAsync("input[data-qa='state']", "CA");
            await Page.FillAsync("input[data-qa='city']", "Los Angeles");
            await Page.FillAsync("input[data-qa='zipcode']", "90001");
            await Page.FillAsync("input[data-qa='mobile_number']", "1234567890");

            await Page.ClickAsync("button[data-qa='create-account']");
            await Expect(Page.Locator("text=Account Created!")).ToBeVisibleAsync();
        }

        // TC 2: Login User with correct email and password
        [Test]
        public async Task TC02_LoginCorrectly()
        {
            // 1. Create a dynamic user first to guarantee it exists
            string email = $"user{System.Guid.NewGuid().ToString().Substring(0, 5)}@test.com";
            string password = "password123";
            await Page.ClickAsync("a[href='/login']");
            await Page.FillAsync("input[data-qa='signup-name']", "Auto User");
            await Page.FillAsync("input[data-qa='signup-email']", email);
            await Page.ClickAsync("button[data-qa='signup-button']");
            await Page.FillAsync("input[data-qa='password']", password);
            await Page.FillAsync("input[data-qa='first_name']", "Auto");
            await Page.FillAsync("input[data-qa='last_name']", "User");
            await Page.FillAsync("input[data-qa='address']", "123 St");
            await Page.SelectOptionAsync("select[data-qa='country']", "United States");
            await Page.FillAsync("input[data-qa='state']", "CA");
            await Page.FillAsync("input[data-qa='city']", "LA");
            await Page.FillAsync("input[data-qa='zipcode']", "90001");
            await Page.FillAsync("input[data-qa='mobile_number']", "1234567890");
            await Page.ClickAsync("button[data-qa='create-account']");

            // Complete account creation and log out
            await Expect(Page.Locator("text=Account Created!")).ToBeVisibleAsync();
            await Page.ClickAsync("a[data-qa='continue-button']");
            await Page.ClickAsync("a[href='/logout']");

            // 2. Perform the actual Login test
            await Page.ClickAsync("a[href='/login']");
            await Expect(Page.Locator("text=Login to your account")).ToBeVisibleAsync();
            await Page.FillAsync("input[data-qa='login-email']", email);
            await Page.FillAsync("input[data-qa='login-password']", password);
            await Page.ClickAsync("button[data-qa='login-button']");

            await Expect(Page.Locator("text=Logged in as")).ToBeVisibleAsync();
        }

        // TC 3: Login User with incorrect email and password
        [Test]
        public async Task TC03_LoginIncorrectly()
        {
            await Page.ClickAsync("a[href='/login']");

            await Page.FillAsync("input[data-qa='login-email']", "wrongemail@test.com");
            await Page.FillAsync("input[data-qa='login-password']", "wrongpassword");
            await Page.ClickAsync("button[data-qa='login-button']");

            await Expect(Page.Locator("text=Your email or password is incorrect!")).ToBeVisibleAsync();
        }

        // TC 4: Logout User
        [Test]
        public async Task TC04_LogoutUser()
        {
            // 1. Create and login a dynamic user
            string email = $"user{System.Guid.NewGuid().ToString().Substring(0, 5)}@test.com";
            await Page.ClickAsync("a[href='/login']");
            await Page.FillAsync("input[data-qa='signup-name']", "Auto User");
            await Page.FillAsync("input[data-qa='signup-email']", email);
            await Page.ClickAsync("button[data-qa='signup-button']");
            await Page.FillAsync("input[data-qa='password']", "pass123");
            await Page.FillAsync("input[data-qa='first_name']", "Auto");
            await Page.FillAsync("input[data-qa='last_name']", "User");
            await Page.FillAsync("input[data-qa='address']", "123 St");
            await Page.SelectOptionAsync("select[data-qa='country']", "United States");
            await Page.FillAsync("input[data-qa='state']", "CA");
            await Page.FillAsync("input[data-qa='city']", "LA");
            await Page.FillAsync("input[data-qa='zipcode']", "90001");
            await Page.FillAsync("input[data-qa='mobile_number']", "1234567890");
            await Page.ClickAsync("button[data-qa='create-account']");
            await Expect(Page.Locator("text=Account Created!")).ToBeVisibleAsync();
            await Page.ClickAsync("a[data-qa='continue-button']");

            // 2. Perform Logout
            await Page.ClickAsync("a[href='/logout']");

            // 3. Verify redirected to login
            await Expect(Page).ToHaveURLAsync(baseUrl + "/login");
        }

        // TC 5: Register User with existing email
        [Test]
        public async Task TC05_RegisterWithExistingEmail()
        {
            string email = $"dup{System.Guid.NewGuid().ToString().Substring(0, 5)}@test.com";

            // 1. Register the email for the first time
            await Page.ClickAsync("a[href='/login']");
            await Page.FillAsync("input[data-qa='signup-name']", "First Time");
            await Page.FillAsync("input[data-qa='signup-email']", email);
            await Page.ClickAsync("button[data-qa='signup-button']");
            await Page.FillAsync("input[data-qa='password']", "pass123");
            await Page.FillAsync("input[data-qa='first_name']", "Auto");
            await Page.FillAsync("input[data-qa='last_name']", "User");
            await Page.FillAsync("input[data-qa='address']", "123 St");
            await Page.SelectOptionAsync("select[data-qa='country']", "United States");
            await Page.FillAsync("input[data-qa='state']", "CA");
            await Page.FillAsync("input[data-qa='city']", "LA");
            await Page.FillAsync("input[data-qa='zipcode']", "90001");
            await Page.FillAsync("input[data-qa='mobile_number']", "1234567890");

            await Page.ClickAsync("button[data-qa='create-account']");

            await Expect(Page.Locator("text=Account Created!")).ToBeVisibleAsync();
            await Page.ClickAsync("a[data-qa='continue-button']");
            await Page.ClickAsync("a[href='/logout']");

            // 2. Try to register with the exact same email again
            await Page.ClickAsync("a[href='/login']");
            await Page.FillAsync("input[data-qa='signup-name']", "Second Time");
            await Page.FillAsync("input[data-qa='signup-email']", email);
            await Page.ClickAsync("button[data-qa='signup-button']");

            await Expect(Page.Locator("text=Email Address already exist!")).ToBeVisibleAsync();
        }

        // TC 6: Contact Us Form
        [Test]
        public async Task TC06_ContactUs()
        {
            await Page.ClickAsync("a[href='/contact_us']");
            await Expect(Page.Locator("text=Get In Touch")).ToBeVisibleAsync();

            await Page.FillAsync("input[data-qa='name']", "John Doe");
            await Page.FillAsync("input[data-qa='email']", "johndoe@test.com");
            await Page.FillAsync("input[data-qa='subject']", "Test Subject");
            await Page.FillAsync("textarea[data-qa='message']", "This is a test message.");

            // Pause to bypass the server's anti-spam protection
            await Page.WaitForTimeoutAsync(2000);

            // Accept the native browser alert
            Page.Dialog += async (_, dialog) => await dialog.AcceptAsync();

            // Force click Submit to bypass overlapping ads
            await Page.Locator("input[data-qa='submit-button']").ClickAsync(new LocatorClickOptions { Force = true });

            // Scope the search to the contact form section to avoid strict mode violation
            var successMessage = Page.Locator("#contact-page").GetByText("Success! Your details have been submitted successfully.");

            await Expect(successMessage).ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions
            {
                Timeout = 15000
            });
        }

        // TC 7: Verify Test Cases Page
        [Test]
        public async Task TC07_VerifyTestCasesPage()
        {
            await Page.ClickAsync("a[href='/test_cases']");
            await Expect(Page).ToHaveURLAsync(baseUrl + "/test_cases");
            await Expect(Page.Locator("b:has-text('Test Cases')")).ToBeVisibleAsync();
        }

        // TC 8: Verify All Products and product detail page
        [Test]
        public async Task TC08_VerifyProductsAndDetails()
        {
            await Page.ClickAsync("a[href='/products']");
            await Expect(Page.Locator(".title.text-center").First).ToHaveTextAsync("All Products");

            await Page.ClickAsync("a[href='/product_details/1']");

            // Verify product details
            await Expect(Page.Locator(".product-information")).ToBeVisibleAsync();
            await Expect(Page.Locator("text=Availability:")).ToBeVisibleAsync();
            await Expect(Page.Locator("text=Condition:")).ToBeVisibleAsync();
            await Expect(Page.Locator("text=Brand:")).ToBeVisibleAsync();
        }

        // TC 9: Search Product
        [Test]
        public async Task TC09_SearchProduct()
        {
            await Page.ClickAsync("a[href='/products']");
            await Expect(Page.Locator("text=All Products")).ToBeVisibleAsync();

            await Page.FillAsync("#search_product", "Blue Top");
            await Page.ClickAsync("#submit_search");

            await Expect(Page.Locator("text=Searched Products")).ToBeVisibleAsync();
            var searchResults = Page.Locator(".productinfo p");

            // Ensure at least one product showed up
            Assert.That(await searchResults.CountAsync(), Is.GreaterThan(0));
        }

        // TC 10: Verify Subscription in home page
        [Test]
        public async Task TC10_VerifySubscription()
        {
            // Scroll to bottom
            await Page.EvaluateAsync("window.scrollTo(0, document.body.scrollHeight)");
            await Expect(Page.Locator("h2:has-text('Subscription')")).ToBeVisibleAsync();

            await Page.FillAsync("#susbscribe_email", "subscribe@test.com");
            await Page.ClickAsync("#subscribe");

            await Expect(Page.Locator("#success-subscribe")).ToHaveTextAsync("You have been successfully subscribed!");
        }

        // --- OPTIONAL REQUIREMENT: Custom Scenarios ---

        // TC_ADD_02: Boundary Value Validation
        [Test]
        public async Task TC_Optional_AddInvalidQuantityToCart()
        {
            await Page.ClickAsync("a[href='/product_details/1']");
            await Expect(Page.Locator(".product-information")).ToBeVisibleAsync();

            var quantityInput = Page.Locator("#quantity");
            await quantityInput.FillAsync("-5");
            await Page.ClickAsync("button.cart");

            await Page.ClickAsync("u:has-text('View Cart')");

            var cartQuantity = Page.Locator("button.disabled");
            string quantityText = await cartQuantity.TextContentAsync() ?? "";

            // Documenting a known bug: The system incorrectly allows negative quantities.
            Assert.That(quantityText, Is.EqualTo("-5"), "Bug documented: System incorrectly allows negative quantities.");
        }
    }
}