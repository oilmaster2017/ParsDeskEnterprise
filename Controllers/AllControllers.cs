using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
public class HomeController : Controller {
    private readonly DataStore _db;
    public HomeController(DataStore db) { _db = db; }
    public IActionResult Index() {
        ViewBag.TotalAssets = _db.Assets.Count;
        ViewBag.ActiveAssets = _db.Assets.Count(a => a.Status == "Ø¯Ø± Ø­Ø§Ù„ Ø§Ø³ØªÙØ§Ø¯Ù‡");
        ViewBag.AvailableAssets = _db.Assets.Count(a => a.Status == "Ù…ÙˆØ¬ÙˆØ¯");
        ViewBag.TotalTickets = _db.Tickets.Count;
        ViewBag.OpenTickets = _db.Tickets.Count(t => t.Status == "Ø¨Ø§Ø²");
        ViewBag.CriticalTickets = _db.Tickets.Count(t => t.Priority == "Ø¨Ø­Ø±Ø§Ù†ÛŒ");
        ViewBag.RecentTickets = _db.Tickets.OrderByDescending(t => t.CreatedAt).Take(5).ToList();
        ViewBag.RecentAssets = _db.Assets.OrderByDescending(a => a.Id).Take(5).ToList();
        return View();
    }
}

[Authorize]
public class AssetController : Controller {
    private readonly DataStore _db;
    public AssetController(DataStore db) { _db = db; }
    public IActionResult Index(string? search, string? status) { 
        var assets = _db.Assets.AsEnumerable();
        if (!string.IsNullOrEmpty(search))
            assets = assets.Where(a => a.Name.Contains(search) || a.Brand.Contains(search) || a.AssetNumber.Contains(search));
        if (!string.IsNullOrEmpty(status) && status != "Ù‡Ù…Ù‡")
            assets = assets.Where(a => a.Status == status);
        ViewBag.Search = search;
        ViewBag.StatusFilter = status ?? "Ù‡Ù…Ù‡";
        return View(assets.ToList()); 
    }
    public IActionResult Create() { return View(new Asset()); }
    [HttpPost]
    public IActionResult Create(Asset a) {
        a.Id = _db.AssetCounter++;
        a.AssetNumber = "AST-" + DateTime.Now.ToString("yyMMdd") + "-" + a.Id.ToString("D3");
        _db.Assets.Add(a);
        TempData["Success"] = "Ø¯Ø§Ø±Ø§ÛŒÛŒ Ø¬Ø¯ÛŒØ¯ Ø¨Ø§ Ù…ÙˆÙÙ‚ÛŒØª Ø«Ø¨Øª Ø´Ø¯";
        return RedirectToAction("Index");
    }
    public IActionResult Edit(int id) { 
        var asset = _db.Assets.FirstOrDefault(a => a.Id == id);
        if (asset == null) return NotFound();
        return View(asset); 
    }
    [HttpPost]
    public IActionResult Edit(Asset a) {
        var existing = _db.Assets.FirstOrDefault(x => x.Id == a.Id);
        if (existing != null) {
            existing.Name = a.Name; existing.Brand = a.Brand; existing.Model = a.Model;
            existing.CPU = a.CPU; existing.RAM = a.RAM; existing.Storage = a.Storage;
            existing.Status = a.Status; existing.Location = a.Location;
            existing.AssignedUser = a.AssignedUser; existing.Department = a.Department;
        }
        TempData["Success"] = "Ø§Ø·Ù„Ø§Ø¹Ø§Øª Ø¨Ø§ Ù…ÙˆÙÙ‚ÛŒØª Ø¨Ø±ÙˆØ²Ø±Ø³Ø§Ù†ÛŒ Ø´Ø¯";
        return RedirectToAction("Index");
    }
    public IActionResult Delete(int id) {
        _db.Assets.RemoveAll(a => a.Id == id);
        TempData["Success"] = "Ø¯Ø§Ø±Ø§ÛŒÛŒ Ù…ÙˆØ±Ø¯ Ù†Ø¸Ø± Ø­Ø°Ù Ø´Ø¯";
        return RedirectToAction("Index");
    }
    public IActionResult Details(int id) {
        var asset = _db.Assets.FirstOrDefault(a => a.Id == id);
        if (asset == null) return NotFound();
        return View(asset);
    }
}

[Authorize]
public class TicketController : Controller {
    private readonly DataStore _db;
    public TicketController(DataStore db) { _db = db; }
    public IActionResult Index(string? priority, string? status) { 
        var tickets = _db.Tickets.OrderByDescending(t => t.CreatedAt).AsEnumerable();
        if (!string.IsNullOrEmpty(priority) && priority != "Ù‡Ù…Ù‡")
            tickets = tickets.Where(t => t.Priority == priority);
        if (!string.IsNullOrEmpty(status) && status != "Ù‡Ù…Ù‡")
            tickets = tickets.Where(t => t.Status == status);
        ViewBag.PriorityFilter = priority ?? "Ù‡Ù…Ù‡";
        ViewBag.StatusFilter = status ?? "Ù‡Ù…Ù‡";
        return View(tickets.ToList()); 
    }
    public IActionResult Create() { return View(new Ticket()); }
    [HttpPost]
    public IActionResult Create(Ticket t) {
        t.Id = _db.TicketCounter++;
        t.TicketNumber = "TKT-" + DateTime.Now.ToString("yyMMdd") + "-" + t.Id.ToString("D3");
        t.Status = "Ø¨Ø§Ø²";
        t.CreatedAt = DateTime.Now;
        _db.Tickets.Add(t);
        TempData["Success"] = "ØªÛŒÚ©Øª Ø¨Ø§ Ù…ÙˆÙÙ‚ÛŒØª Ø«Ø¨Øª Ø´Ø¯";
        return RedirectToAction("Index");
    }
    public IActionResult Details(int id) { 
        var ticket = _db.Tickets.FirstOrDefault(t => t.Id == id);
        if (ticket == null) return NotFound();
        return View(ticket); 
    }
    [HttpPost]
    public IActionResult ChangeStatus(int id, string status) {
        var ticket = _db.Tickets.FirstOrDefault(t => t.Id == id);
        if (ticket != null) ticket.Status = status;
        return RedirectToAction("Details", new { id });
    }
}

public class AccountController : Controller {
    [HttpGet]
    public IActionResult Login() { return View(); }
    [HttpPost]
    public async Task<IActionResult> Login(string username, string password, bool rememberMe) {
        if (username == "admin" && password == "admin123") {
            var claims = new[] { new Claim(ClaimTypes.Name, username), new Claim(ClaimTypes.Role, "Admin"), new Claim("FullName", "Ù…Ø¯ÛŒØ± Ø³ÛŒØ³ØªÙ…") };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity), new AuthenticationProperties { IsPersistent = rememberMe, ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8) });
            return RedirectToAction("Index", "Home");
        }
        ViewBag.Error = "Ù†Ø§Ù… Ú©Ø§Ø±Ø¨Ø±ÛŒ ÛŒØ§ Ø±Ù…Ø² Ø¹Ø¨ÙˆØ± Ø§Ø´ØªØ¨Ø§Ù‡ Ø§Ø³Øª";
        return View();
    }
    public async Task<IActionResult> Logout() { await HttpContext.SignOutAsync(); return RedirectToAction("Login"); }
}

public class ReportController : Controller {
    private readonly DataStore _db;
    public ReportController(DataStore db) { _db = db; }
    public IActionResult Index() {
        ViewBag.TotalAssets = _db.Assets.Count;
        ViewBag.InUse = _db.Assets.Count(a => a.Status == "Ø¯Ø± Ø­Ø§Ù„ Ø§Ø³ØªÙØ§Ø¯Ù‡");
        ViewBag.Available = _db.Assets.Count(a => a.Status == "Ù…ÙˆØ¬ÙˆØ¯");
        ViewBag.Repair = _db.Assets.Count(a => a.Status == "Ø¯Ø± Ø­Ø§Ù„ ØªØ¹Ù…ÛŒØ±");
        ViewBag.TotalTickets = _db.Tickets.Count;
        ViewBag.OpenTickets = _db.Tickets.Count(t => t.Status == "Ø¨Ø§Ø²");
        ViewBag.ClosedTickets = _db.Tickets.Count(t => t.Status == "Ø¨Ø³ØªÙ‡ Ø´Ø¯Ù‡");
        return View();
    }
}
