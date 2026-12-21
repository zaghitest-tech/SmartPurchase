using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartPurchase.Data;
using SmartPurchase.Models;

namespace SmartPurchase.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        // كنجيبو قاعدة البيانات تلقائياً عبر Injection de dépendances
        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // 1. فتح صفحة تسجيل الدخول (GET)
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Home");

            return View();
        }

        // 2. التحقق من البيانات وتسجيل الدخول (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // البحث عن المستخدم بالإيميل، وشرط يكون حسابه مفعّل (Actif == true)
            var user = await _context.Utilisateurs
                .FirstOrDefaultAsync(u => u.Email == model.Email && u.Actif);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Email ou mot de passe incorrect.");
                return View(model);
            }

            // التحقق من كلمة السر المشفرة
            var hasher = new PasswordHasher<Utilisateur>();
            var result = hasher.VerifyHashedPassword(user, user.MotDePasseHash, model.MotDePasse);

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(string.Empty, "Email ou mot de passe incorrect.");
                return View(model);
            }

            // 3. صناعة "بطاقة الدخول" (Claims) بالمعلومات الضرورية + الدور ديالو
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.NomComplet),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role) // هنا خدمات خاصية Polymorphisme!
            };

            if (user.ServiceId.HasValue)
                claims.Add(new Claim("ServiceId", user.ServiceId.Value.ToString()));

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            // تسجيل الدخول وحفظ الكوكي المشفر فـ المتصفح
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Index", "Home");
        }

        // 3. تسجيل الخروج (مسح الكوكي)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        // 4. صفحة "ممنوع الدخول" إيلا حاول يدخل لصفحة ماشي ديال دورو
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}