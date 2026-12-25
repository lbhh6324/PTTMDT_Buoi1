using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _88242020347_LuBichHa.Data;
using _88242020347_LuBichHa.Models;

namespace _88242020347_LuBichHa.Controllers;

public class CartController : Controller
{
    private readonly ApplicationDbContext _context;
    private const string CART_KEY = "CINEPATH_CART";

    public CartController(ApplicationDbContext context)
    {
        _context = context;
    }

    private List<CartItem> GetCart()
    {
        var sessionData = HttpContext.Session.GetString(CART_KEY);
        if (string.IsNullOrEmpty(sessionData))
            return new List<CartItem>();
        return JsonSerializer.Deserialize<List<CartItem>>(sessionData) ?? new List<CartItem>();
    }

    private void SaveCart(List<CartItem> cart)
    {
        HttpContext.Session.SetString(CART_KEY, JsonSerializer.Serialize(cart));
    }

    public IActionResult Index()
    {
        var cart = GetCart();
        ViewBag.GrandTotal = cart.Sum(x => x.Total);
        return View(cart);
    }

    public async Task<IActionResult> AddToCart(int id)
    {
        var product = await _context.Movies.FindAsync(id);
        if (product == null) return NotFound();

        var cart = GetCart();
        var item = cart.FirstOrDefault(c => c.MovieID == id);
        if (item != null)
        {
            item.Quantity++;
        }
        else
        {
            cart.Add(new CartItem
            {
                MovieID = product.ID,
                Title = product.Title,
                PicturePath = product.PicturePath,
                Price = product.Price,
                Quantity = 1
            });
        }
        SaveCart(cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult UpdateQuantity(int id, int quantity)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(c => c.MovieID == id);
        if (item != null)
        {
            if (quantity <= 0)
                cart.Remove(item);
            else
                item.Quantity = quantity;
            SaveCart(cart);
        }
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Remove(int id)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(c => c.MovieID == id);
        if (item != null)
        {
            cart.Remove(item);
            SaveCart(cart);
        }
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    public IActionResult Checkout()
    {
        var cart = GetCart();
        if (!cart.Any()) return RedirectToAction(nameof(Index));

        ViewBag.Cart = cart;
        ViewBag.GrandTotal = cart.Sum(x => x.Total);
        return View(new ShippingDetail());
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(ShippingDetail shipping)
    {
        var cart = GetCart();
        if (!cart.Any()) return RedirectToAction(nameof(Index));

        if (ModelState.IsValid)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Guest";
            var hoaDon = new HoaDon
            {
                UserID = userId,
                TenKhachHang = shipping.ReceiverName,
                SoDienThoai = shipping.PhoneNumber,
                DiaChi = shipping.Address,
                NgayDat = DateTime.Now,
                TongTien = cart.Sum(x => x.Total),
                TrangThai = "Đã đặt hàng"
            };
            _context.HoaDons.Add(hoaDon);
            await _context.SaveChangesAsync();

            foreach (var item in cart)
            {
                _context.ChiTietHoaDons.Add(new ChiTietHoaDon
                {
                    HoaDonID = hoaDon.ID,
                    MovieID = item.MovieID,
                    SoLuong = item.Quantity,
                    DonGia = item.Price
                });
            }

            shipping.HoaDonID = hoaDon.ID;
            _context.ShippingDetails.Add(shipping);
            await _context.SaveChangesAsync();

            HttpContext.Session.Remove(CART_KEY);
            return RedirectToAction(nameof(OrderConfirmation), new { id = hoaDon.ID });
        }

        ViewBag.Cart = cart;
        ViewBag.GrandTotal = cart.Sum(x => x.Total);
        return View(shipping);
    }

    [Authorize]
    public async Task<IActionResult> OrderConfirmation(int id)
    {
        var hoaDon = await _context.HoaDons
            .Include(h => h.ChiTietHoaDons)
            .ThenInclude(c => c.Movie)
            .FirstOrDefaultAsync(h => h.ID == id);
        if (hoaDon == null) return NotFound();

        ViewBag.Shipping = await _context.ShippingDetails.FirstOrDefaultAsync(s => s.HoaDonID == id);
        return View(hoaDon);
    }

    [Authorize]
    public async Task<IActionResult> MyOrders()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var orders = await _context.HoaDons
            .Where(h => h.UserID == userId)
            .OrderByDescending(h => h.NgayDat)
            .ToListAsync();
        return View(orders);
    }
}