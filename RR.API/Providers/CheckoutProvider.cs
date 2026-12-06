using Microsoft.AspNetCore.Identity;
using Stripe;
using RR.API.DTOs;

namespace RR.API.Providers
{
    public class CheckoutProvider
    {
        private readonly IConfiguration _configuration;
        private readonly UserManager<IdentityUser> _userManager;

        public CheckoutProvider(IConfiguration configuration, UserManager<IdentityUser> userManager)
        {
            _configuration = configuration;
            _userManager = userManager;
        }

        public StripeList<Product> GetProducts()
        {
            StripeConfiguration.ApiKey = _configuration["Stripe:SecretKey"];
            var service = new ProductService();
            return service.List(new ProductListOptions { Limit = 3 });
        }

        public async Task<Stripe.Checkout.Session> CreateCheckoutSession(CheckoutSessionDTO model)
        {
            StripeConfiguration.ApiKey = _configuration["Stripe:SecretKey"];
            var user = await _userManager.FindByIdAsync(model.CustomerId);
            var amount = model.BookingFee * 100;

            var options = new Stripe.Checkout.SessionCreateOptions
            {
                SuccessUrl = "http://localhost:3000/booking-success",
                CancelUrl = "http://localhost:3000/booking-cancel",
                Mode = "payment",
                LineItems = new List<Stripe.Checkout.SessionLineItemOptions>
                {
                    new Stripe.Checkout.SessionLineItemOptions
                    {
                        PriceData = new Stripe.Checkout.SessionLineItemPriceDataOptions
                        {
                            Currency = "zar",
                            ProductData = new Stripe.Checkout.SessionLineItemPriceDataProductDataOptions
                            {
                                Name = "Rehearsal Booking"
                            },
                            UnitAmount = amount
                        },
                        Quantity = 1
                    }
                },
                CustomerEmail = user.Email
            };

            var service = new Stripe.Checkout.SessionService();
            return service.Create(options);
        }
    }
}
