using ETravelApi.DTOs.Account;
using ETravelApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using System.Security.Claims;
using ETravelApi.Interfaces;
using Microsoft.EntityFrameworkCore;
using ETravelApi.Data;
using ETravelApi.Models.Customer;
using System.Linq;

namespace ETravelApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly IUserService _userService;
        private readonly ApplicationDbContext _context;

        public CartController(UserManager<User> userManager, IUserService userService, ApplicationDbContext context)
        {
            _userManager = userManager;
            _userService = userService;
            _context = context;
        }



        [HttpPost("add-to-cart")]
        public async Task<IActionResult> AddToCart(int packageId)
        {
            var user = await GetCurrentUserAsync();

            if (user == null)
            {
                return Unauthorized();
            }

            _context.CartItem.Add(new CartItem
            {
                ProductId = packageId,
                Quantity = 1,
                CustomerDataId = user.CustomerData.CustomerDataId
            });
            await _context.SaveChangesAsync();


            return Ok(new JsonResult(new { title = "Added to the cart", message = "The package has been successfully added to the cart" }));
        }



        [HttpPost("remove-from-cart")]
        public async Task<IActionResult> RemoveFromCart(int cartItemId)
        {
            var user = await GetCurrentUserAsync();
            if (user == null)
            {
                return Unauthorized();
            }
            var cartItem = _context.CartItem.FirstOrDefault(m => m.CartItemId == cartItemId && m.CustomerDataId == user.CustomerData.CustomerDataId);
            if (cartItem == null)
            {
                return NotFound();
            }
            _context.CartItem.Remove(cartItem);
            await _context.SaveChangesAsync();
            return Ok(new JsonResult(new { title = "Removed from the cart", message = "The package has been successfully removed from the cart" }));
        }



        [HttpGet("incre")]
        public async Task<IActionResult> IncreaseQuantity(int cartItemId)
        {
            var user = await GetCurrentUserAsync();
            if (user == null)
            {
                return Unauthorized();
            }
            var cartItem = _context.CartItem.FirstOrDefault(m => m.CartItemId == cartItemId && m.CustomerDataId == user.CustomerData.CustomerDataId);
            if (cartItem == null)
            {
                return NotFound();
            }
            cartItem.Quantity++;
            await _context.SaveChangesAsync();
            return Ok(new JsonResult(new { title = "Increased quantity", message = "The quantity has been successfully increased" }));
        }



        [HttpGet("decre")]
        public async Task<IActionResult> DecreaseQuantity(int cartItemId)
        {
            var user = await GetCurrentUserAsync();
            if (user == null)
            {
                return Unauthorized();
            }
            var cartItem = _context.CartItem.FirstOrDefault(m => m.CartItemId == cartItemId && m.CustomerDataId == user.CustomerData.CustomerDataId);
            if (cartItem == null)
            {
                return NotFound();
            }
            if (cartItem.Quantity > 1)
            {
                cartItem.Quantity--;
                await _context.SaveChangesAsync();
                return Ok(new JsonResult(new { title = "Decreased quantity", message = "The quantity has been successfully decreased" }));
            }
            return BadRequest(new JsonResult(new { title = "Invalid quantity", message = "The quantity cannot be less than 1" }));
        }



        [HttpGet("items-price")]
        public float ItemsPrice(int packageId, int quantity)
        {
            var package = _context.Packages.AsNoTracking().FirstOrDefault(m => m.PackageId == packageId);

            return package.Price * quantity;
        }


        [HttpGet("cart-price")]
        public async Task<float> CartPriceAsync()
        {
            float cartPrice = 0;
            var user = await GetCurrentUserAsync();

            if (user == null)
            {
                return 0;
            }

            foreach (var item in user.CustomerData.Cart)
            {
                cartPrice = cartPrice + CartItemsPrice(item.ProductId, item.Quantity);
            }

            return cartPrice;
        }






        private async Task<User?> GetCurrentUserAsync()
        {
            //// Get the user ID of the currently logged-in user
            //string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);


            // Asynchronously get the user ID of the currently logged-in user
            string? userId = await Task.Run(() => User.FindFirstValue(ClaimTypes.NameIdentifier));

            if (userId == null)
            {
                return null;
            }

            // Retrieve the AppUser object from the database
            User? user = await _userManager.FindByIdAsync(userId);

            // Now you have access to the custom properties like FirstName, LastName, etc.
            // ...


            return user;
        }


        public float CartItemsPrice(int packageId, int quantity)
        {
            var package = _context.Packages.AsNoTracking().FirstOrDefault(m => m.PackageId == packageId);

            return package.Price * quantity;
        }
    }
}