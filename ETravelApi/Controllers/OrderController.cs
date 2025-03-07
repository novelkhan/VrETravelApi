using ETravelApi.Models;
using ETravelApi.Models.Order;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ETravelApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly ApplicationDbContext _context;

        public OrderController(UserManager<User> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }


        //[HttpPost("cart-checkout")]
        //public async Task<IActionResult> CartCheckout(int[] selectedCartItemsId)
        //{
        //    var user = await GetCurrentUserAsync();
        //    if (user == null || user.CustomerData == null)
        //    {
        //        return Unauthorized();
        //    }

        //    var selectedCartItems = user.CustomerData.Cart.Where(item => selectedCartItemsId.Contains(item.CartItemId)).ToList();
        //    var order = new Order
        //    {
        //        CustomerId = user.Id,
        //        OrderDate = DateTime.UtcNow,
        //        OrderItems = selectedCartItems.Select(item => new OrderItem
        //        {
        //            ProductId = item.ProductId,
        //            ProductName = GetProductName(item.ProductId),
        //            ProductImage = GetProductImage(item.ProductId),
        //            Quantity = item.Quantity,
        //            PerUnitPrice = GetProductPrice(item.ProductId),
        //            TotalPrice = item.Quantity * GetProductPrice(item.ProductId)
        //        }).ToList(),
        //        TotalAmount = selectedCartItems.Sum(item => item.Quantity * GetProductPrice(item.ProductId)),
        //        IsPaid = true,
        //        IsShipped = false,
        //        ShippingDate = null
        //    };
        //    _context.Orders.Add(order);
        //    await _context.SaveChangesAsync();
        //    foreach (var cartItemId in selectedCartItemsId)
        //    {
        //        RemoveFromCart(cartItemId);
        //    }
        //    return Ok(new { message = "Order placed successfully." });
        //}


        [HttpPost("cart-checkout")]
        public async Task<IActionResult> CartCheckout([FromBody] int[] selectedCartItemsId)
        {
            var user = await GetCurrentUserAsync();
            if (user == null || user.CustomerData == null)
            {
                return Unauthorized();
            }

            var selectedCartItems = user.CustomerData.Cart
                .Where(item => selectedCartItemsId.Contains(item.CartItemId))
                .ToList();

            if (!selectedCartItems.Any())
            {
                return BadRequest("No items selected for checkout.");
            }

            var order = new Order
            {
                CustomerId = user.Id,
                OrderDate = DateTime.UtcNow,
                OrderItems = new List<OrderItem>(),
                TotalAmount = 0,
                IsPaid = true,
                IsShipped = false
            };

            foreach (var item in selectedCartItems)
            {
                var product = await _context.Packages.Include(pd => pd.PackageData).ThenInclude(pi => pi.PackageImages).FirstOrDefaultAsync(p => p.PackageId == item.ProductId);
                if (product == null) continue;

                var orderItem = new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = product.PackageName,
                    ProductImage = product.PackageData?.PackageImages?.FirstOrDefault()?.filebytes,
                    Quantity = item.Quantity,
                    PerUnitPrice = product.Price,
                    TotalPrice = item.Quantity * product.Price
                };

                order.OrderItems.Add(orderItem);
                order.TotalAmount += orderItem.TotalPrice;
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            //await RemoveFromCart(selectedCartItemsId);
            foreach (var cartItemId in selectedCartItemsId)
            {
                await RemoveFromCart(cartItemId);
            }

            return Ok(new { message = "Order placed successfully.", orderId = order.OrderId });
        }



        //[HttpPost("single-checkout")]
        //public async Task<IActionResult> SingleCheckout(int packageId)
        //{
        //    var user = await GetCurrentUserAsync();
        //    if (user == null)
        //    {
        //        return Unauthorized();
        //    }
        //    var order = new Order
        //    {
        //        CustomerId = user.Id,
        //        OrderDate = DateTime.UtcNow,
        //        OrderItems = new[]
        //        {
        //            new OrderItem
        //            {
        //                ProductId = packageId,
        //                ProductName = GetProductName(packageId),
        //                ProductImage = GetProductImage(packageId),
        //                Quantity = 1,
        //                PerUnitPrice = GetProductPrice(packageId),
        //                TotalPrice = GetProductPrice(packageId)
        //            }
        //        }.ToList(),
        //        TotalAmount = GetProductPrice(packageId),
        //        IsPaid = true,
        //        IsShipped = false,
        //        ShippingDate = null
        //    };
        //    _context.Orders.Add(order);
        //    await _context.SaveChangesAsync();
        //    return Ok(new { message = "Order placed successfully." });
        //}


        [HttpPost("single-checkout")]
        public async Task<IActionResult> SingleCheckout([FromBody] int packageId)
        {
            var user = await GetCurrentUserAsync();
            if (user == null)
            {
                return Unauthorized();
            }

            var product = await _context.Packages.Include(pd => pd.PackageData).ThenInclude(pi => pi.PackageImages).FirstOrDefaultAsync(p => p.PackageId == packageId);
            if (product == null)
            {
                return NotFound("Package not found.");
            }

            var order = new Order
            {
                CustomerId = user.Id,
                OrderDate = DateTime.UtcNow,
                OrderItems = new List<OrderItem>
                {
                    new OrderItem
                    {
                        ProductId = packageId,
                        ProductName = product.PackageName,
                        ProductImage = product.PackageData?.PackageImages?.FirstOrDefault()?.filebytes,
                        Quantity = 1,
                        PerUnitPrice = product.Price,
                        TotalPrice = product.Price
                    }
                },
                TotalAmount = product.Price,
                IsPaid = true,
                IsShipped = false
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Order placed successfully.", orderId = order.OrderId });
        }





        //[HttpPost("order-details")]
        //public async Task<IActionResult> OrderDetails(int orderId)
        //{
        //    var user = await GetCurrentUserAsync();
        //    if (user == null)
        //    {
        //        return Unauthorized();
        //    }
        //    var order = _context.Orders
        //        .Include(o => o.OrderItems)
        //        .FirstOrDefault(o => o.OrderId == orderId && o.CustomerId == user.Id);
        //    if (order == null)
        //    {
        //        return NotFound();
        //    }
        //    var orderDetails = new
        //    {
        //        orderId = order.OrderId,
        //        orderDate = order.OrderDate,
        //        totalAmount = order.TotalAmount,
        //        isPaid = order.IsPaid,
        //        isShipped = order.IsShipped,
        //        shippingDate = order.ShippingDate,
        //        orderItems = order.OrderItems.Select(oi => new
        //        {
        //            productId = oi.ProductId,
        //            productName = oi.ProductName,
        //            productImage = oi.ProductImage,
        //            quantity = oi.Quantity,
        //            perUnitPrice = oi.PerUnitPrice,
        //            totalPrice = oi.TotalPrice
        //        }).ToList()
        //    };
        //    return Ok(orderDetails);
        //}



        //[HttpPost("order-details")]
        //public async Task<IActionResult> OrderDetails([FromBody] int orderId)
        //{
        //    var user = await GetCurrentUserAsync();
        //    if (user == null)
        //    {
        //        return Unauthorized();
        //    }
        //    var order = _context.Orders
        //        .Include(o => o.OrderItems)
        //        .FirstOrDefault(o => o.OrderId == orderId && o.CustomerId == user.Id);
        //    if (order == null)
        //    {
        //        return NotFound();
        //    }
        //    var orderDetails = new
        //    {
        //        orderId = order.OrderId,
        //        orderDate = order.OrderDate,
        //        totalAmount = order.TotalAmount,
        //        isPaid = order.IsPaid,
        //        isShipped = order.IsShipped,
        //        shippingDate = order.ShippingDate,
        //        orderItems = order.OrderItems.Select(oi => new
        //        {
        //            productId = oi.ProductId,
        //            productName = oi.ProductName,
        //            productImage = oi.ProductImage,
        //            quantity = oi.Quantity,
        //            perUnitPrice = oi.PerUnitPrice,
        //            totalPrice = oi.TotalPrice
        //        }).ToList()
        //    };
        //    return Ok(orderDetails);
        //}



        [HttpPost("order-details")]
        public async Task<IActionResult> OrderDetails([FromBody] OrderDetailsRequest request)
        {
            if (request == null || request.OrderId <= 0)
            {
                return BadRequest("Invalid order ID.");
            }

            var user = await GetCurrentUserAsync();
            if (user == null)
            {
                return Unauthorized();
            }

            var order = _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefault(o => o.OrderId == request.OrderId && o.CustomerId == user.Id);
            if (order == null)
            {
                return NotFound();
            }

            var orderDetails = new
            {
                orderId = order.OrderId,
                orderDate = order.OrderDate,
                totalAmount = order.TotalAmount,
                isPaid = order.IsPaid,
                isShipped = order.IsShipped,
                shippingDate = order.ShippingDate,
                orderItems = order.OrderItems.Select(oi => new
                {
                    productId = oi.ProductId,
                    productName = oi.ProductName,
                    productImage = oi.ProductImage,
                    quantity = oi.Quantity,
                    perUnitPrice = oi.PerUnitPrice,
                    totalPrice = oi.TotalPrice
                }).ToList()
            };
            return Ok(orderDetails);
        }

        public class OrderDetailsRequest
        {
            public int OrderId { get; set; }
        }



        [HttpPost("order-history")]
        public async Task<IActionResult> OrderHistory()
        {
            var user = await GetCurrentUserAsync();
            if (user == null)
            {
                return Unauthorized();
            }
            var orders = _context.Orders
                .Where(o => o.CustomerId == user.Id)
                .Select(o => new
                {
                    orderId = o.OrderId,
                    orderDate = o.OrderDate,
                    totalAmount = o.TotalAmount,
                    isPaid = o.IsPaid,
                    isShipped = o.IsShipped,
                    shippingDate = o.ShippingDate,
                    orderItems = o.OrderItems.Select(oi => new
                    {
                        productId = oi.ProductId,
                        productName = oi.ProductName,
                        productImage = oi.ProductImage,
                        quantity = oi.Quantity,
                        perUnitPrice = oi.PerUnitPrice,
                        totalPrice = oi.TotalPrice
                    }).ToList()
                }).ToList();
            return Ok(orders);
        }



        private async Task<User> GetCurrentUserAsync()
        {
            #pragma warning disable CS8603 // Possible null reference return.
            return await _userManager.Users
                .Include(u => u.CustomerData) // Ensure CustomerData is loaded
                .ThenInclude(cd => cd.Cart)   // Ensure Cart is loaded
                .FirstOrDefaultAsync(u => u.Id == User.FindFirstValue(ClaimTypes.NameIdentifier));
            #pragma warning restore CS8603 // Possible null reference return.
        }

        private async Task<IActionResult> RemoveFromCart(int cartItemId)
        {
            try
            {
                // Validate input
                if (cartItemId <= 0)
                {
                    return BadRequest("Invalid cart item ID.");
                }

                // Get current user
                var user = await GetCurrentUserAsync();
                if (user == null || user.CustomerData == null)
                {
                    return Unauthorized("User not found or customer data is missing.");
                }

                // Find the cart item
                var cartItem = await _context.CartItem
                    .SingleOrDefaultAsync(m => m.CartItemId == cartItemId && m.CustomerDataId == user.CustomerData.CustomerDataId);

                if (cartItem == null)
                {
                    return NotFound("Cart item not found.");
                }

                // Remove the cart item
                _context.CartItem.Remove(cartItem);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Cart item removed successfully." });
            }
            catch (Exception ex)
            {
                // Log the error (optional: you can log it to a file or database if needed)
                // For now, we are returning a generic error message
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }
        }

        private float GetProductPrice(int packageId)
        {
            var package = _context.Packages.AsNoTracking().FirstOrDefault(m => m.PackageId == packageId);
            return package?.Price ?? 0;
        }

        private string GetProductName(int packageId)
        {
            var package = _context.Packages.AsNoTracking().FirstOrDefault(m => m.PackageId == packageId);
            return package?.PackageName ?? "";
        }

        private byte[] GetProductImage(int packageId)
        {
            //var package = _context.Packages.Include(pd => pd.PackageData)
            //    .AsNoTracking()
            //    .FirstOrDefault(m => m.PackageId == packageId);
            var package = _context.Packages.Include(pd => pd.PackageData) // Include package details
                    .ThenInclude(pd => pd.PackageImages) // Include associated images
                    .FirstOrDefault(p => p.PackageId == packageId);

            if (package == null)
            {
                Console.WriteLine($"Package with ID {packageId} not found.");
                return null;
            }

            if (package.PackageData == null)
            {
                Console.WriteLine($"PackageData is null for package ID {packageId}");
                return null;
            }

            if (package.PackageData.PackageImages == null || !package.PackageData.PackageImages.Any())
            {
                Console.WriteLine($"No images found for package ID {packageId}");
                return null;
            }

            return package.PackageData.PackageImages.FirstOrDefault()?.filebytes;
        }
    }
}