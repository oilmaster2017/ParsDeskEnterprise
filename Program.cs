using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o => { o.LoginPath = "/Account/Login"; o.ExpireTimeSpan = TimeSpan.FromHours(8); });
builder.Services.AddSingleton<DataStore>();

var app = builder.Build();
app.UseStaticFiles(); app.UseRouting();
app.UseAuthentication(); app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

var db = app.Services.GetRequiredService<DataStore>();
if (!db.Assets.Any()) {
    db.Assets.Add(new Asset { Id=1, AssetNumber="AST-1402-001", Name="Ú©Ø§Ù…Ù¾ÛŒÙˆØªØ± Ø¯Ø³Ú©ØªØ§Ù¾", Brand="Dell", Model="OptiPlex 7080", CPU="Core i7", RAM="16GB", Storage="512GB SSD", Status="Ø¯Ø± Ø­Ø§Ù„ Ø§Ø³ØªÙØ§Ø¯Ù‡", Location="Ø·Ø¨Ù‚Ù‡ Û² - Ø§ØªØ§Ù‚ Û²Û°Û±", AssignedUser="Ø¹Ù„ÛŒ Ù…Ø­Ù…Ø¯ÛŒ", Department="ÙÙ†Ø§ÙˆØ±ÛŒ Ø§Ø·Ù„Ø§Ø¹Ø§Øª" });
    db.Assets.Add(new Asset { Id=2, AssetNumber="AST-1402-002", Name="Ù„Ù¾ ØªØ§Ù¾", Brand="HP", Model="EliteBook 840", CPU="Core i5", RAM="8GB", Storage="256GB SSD", Status="Ù…ÙˆØ¬ÙˆØ¯", Location="Ø§Ù†Ø¨Ø§Ø± Ù…Ø±Ú©Ø²ÛŒ", AssignedUser="-", Department="-" });
    db.Assets.Add(new Asset { Id=3, AssetNumber="AST-1402-003", Name="Ù…Ø§Ù†ÛŒØªÙˆØ±", Brand="Samsung", Model="S24R350", Status="Ø¯Ø± Ø­Ø§Ù„ Ø§Ø³ØªÙØ§Ø¯Ù‡", Location="Ø·Ø¨Ù‚Ù‡ Û± - Ø§ØªØ§Ù‚ Û±Û°Ûµ", AssignedUser="Ù…Ø±ÛŒÙ… Ø§Ø­Ù…Ø¯ÛŒ", Department="Ù…Ø§Ù„ÛŒ" });
    db.Assets.Add(new Asset { Id=4, AssetNumber="AST-1402-004", Name="Ù¾Ø±ÛŒÙ†ØªØ±", Brand="Canon", Model="LBP226dw", Status="Ø¯Ø± Ø­Ø§Ù„ ØªØ¹Ù…ÛŒØ±", Location="ÙˆØ§Ø­Ø¯ Ù¾Ø´ØªÛŒØ¨Ø§Ù†ÛŒ", AssignedUser="-", Department="ÙÙ†Ø§ÙˆØ±ÛŒ Ø§Ø·Ù„Ø§Ø¹Ø§Øª" });
    db.Assets.Add(new Asset { Id=5, AssetNumber="AST-1402-005", Name="Ø³Ø±ÙˆØ±", Brand="HPE", Model="ProLiant DL380", CPU="Xeon Silver", RAM="64GB", Storage="4TB RAID", Status="ÙØ¹Ø§Ù„", Location="Ø¯ÛŒØªØ§Ø³Ù†ØªØ±", AssignedUser="Ù…Ø¯ÛŒØ± Ø³ÛŒØ³ØªÙ…", Department="ÙÙ†Ø§ÙˆØ±ÛŒ Ø§Ø·Ù„Ø§Ø¹Ø§Øª" });
    db.Assets.Add(new Asset { Id=6, AssetNumber="AST-1402-006", Name="Ø³ÙˆÛŒÛŒÚ† Ø´Ø¨Ú©Ù‡", Brand="Cisco", Model="Catalyst 2960", Status="ÙØ¹Ø§Ù„", Location="Ø±Ú© Ø´Ø¨Ú©Ù‡", AssignedUser="-", Department="ÙÙ†Ø§ÙˆØ±ÛŒ Ø§Ø·Ù„Ø§Ø¹Ø§Øª" });
    db.Assets.Add(new Asset { Id=7, AssetNumber="AST-1402-007", Name="Ù„Ù¾ ØªØ§Ù¾", Brand="Lenovo", Model="ThinkPad X1", CPU="Core i7", RAM="16GB", Storage="512GB SSD", Status="Ø¯Ø± Ø­Ø§Ù„ Ø§Ø³ØªÙØ§Ø¯Ù‡", Location="Ø·Ø¨Ù‚Ù‡ Û³ - Ø§ØªØ§Ù‚ Û³Û°Û²", AssignedUser="Ø­Ø³ÛŒÙ† Ø±Ø¶Ø§ÛŒÛŒ", Department="Ø¨Ø§Ø²Ø§Ø±ÛŒØ§Ø¨ÛŒ" });
    db.AssetCounter = 8;
}
if (!db.Tickets.Any()) {
    db.Tickets.Add(new Ticket { Id=1, TicketNumber="TKT-1402-001", Subject="Ú©Ø§Ø± Ù†Ú©Ø±Ø¯Ù† Ù¾Ø±ÛŒÙ†ØªØ±", Description="Ù¾Ø±ÛŒÙ†ØªØ± Ø·Ø¨Ù‚Ù‡ Ø¯ÙˆÙ… Ø®Ø·Ø§ÛŒ Ú©Ø§ØºØ° Ù…ÛŒØ¯Ù‡Ø¯", Priority="Ø²ÛŒØ§Ø¯", Status="Ø¨Ø§Ø²", Requester="Ø¹Ù„ÛŒ Ù…Ø­Ù…Ø¯ÛŒ", CreatedAt=DateTime.Now.AddHours(-2) });
    db.Tickets.Add(new Ticket { Id=2, TicketNumber="TKT-1402-002", Subject="Ø¯Ø±Ø®ÙˆØ§Ø³Øª Ù†ØµØ¨ Ù†Ø±Ù… Ø§ÙØ²Ø§Ø±", Description="Ù†ØµØ¨ Microsoft Office Ø±ÙˆÛŒ Ø³ÛŒØ³ØªÙ… Ø¬Ø¯ÛŒØ¯", Priority="Ù…ØªÙˆØ³Ø·", Status="Ø¯Ø± Ø­Ø§Ù„ Ø¨Ø±Ø±Ø³ÛŒ", Requester="Ù…Ø±ÛŒÙ… Ø§Ø­Ù…Ø¯ÛŒ", CreatedAt=DateTime.Now.AddHours(-5) });
    db.Tickets.Add(new Ticket { Id=3, TicketNumber="TKT-1402-003", Subject="Ù‚Ø·Ø¹ Ø´Ø¯Ù† Ø§ÛŒÙ†ØªØ±Ù†Øª", Description="Ø§Ø² ØµØ¨Ø­ Ø§ÛŒÙ†ØªØ±Ù†Øª Ù‚Ø·Ø¹ Ø´Ø¯Ù‡", Priority="Ø¨Ø­Ø±Ø§Ù†ÛŒ", Status="Ø¯Ø± Ø­Ø§Ù„ Ø¨Ø±Ø±Ø³ÛŒ", Requester="Ø­Ø³ÛŒÙ† Ø±Ø¶Ø§ÛŒÛŒ", CreatedAt=DateTime.Now.AddHours(-1) });
    db.Tickets.Add(new Ticket { Id=4, TicketNumber="TKT-1402-004", Subject="ØªØ¹ÙˆÛŒØ¶ Ù…ÙˆØ³", Description="Ù…ÙˆØ³ Ø®Ø±Ø§Ø¨ Ø´Ø¯Ù‡ Ù†ÛŒØ§Ø² Ø¨Ù‡ ØªØ¹ÙˆÛŒØ¶", Priority="Ú©Ù…", Status="Ø¨Ø§Ø²", Requester="Ø²Ù‡Ø±Ø§ Ø­Ø³ÛŒÙ†ÛŒ", CreatedAt=DateTime.Now.AddDays(-1) });
    db.Tickets.Add(new Ticket { Id=5, TicketNumber="TKT-1402-005", Subject="Ø®Ø·Ø§ÛŒ ØµÙØ­Ù‡ Ø¢Ø¨ÛŒ", Description="Ø³ÛŒØ³ØªÙ… Ù…Ø±ØªØ¨Ø§ Ø±ÛŒØ³ØªØ§Ø±Øª Ù…ÛŒØ´ÙˆØ¯", Priority="Ø¨Ø­Ø±Ø§Ù†ÛŒ", Status="Ø¯Ø± Ø­Ø§Ù„ Ø¨Ø±Ø±Ø³ÛŒ", Requester="Ù…Ø­Ù…Ø¯ Ú©Ø±ÛŒÙ…ÛŒ", CreatedAt=DateTime.Now.AddMinutes(-30) });
    db.TicketCounter = 6;
}
app.Run();

public class Asset {
    public int Id {get;set;}
    public string AssetNumber {get;set;}
    public string Name {get;set;}
    public string Brand {get;set;}
    public string Model {get;set;}
    public string CPU {get;set;}
    public string RAM {get;set;}
    public string Storage {get;set;}
    public string Status {get;set;}
    public string Location {get;set;}
    public string AssignedUser {get;set;}
    public string Department {get;set;}
}
public class Ticket {
    public int Id {get;set;}
    public string TicketNumber {get;set;}
    public string Subject {get;set;}
    public string Description {get;set;}
    public string Priority {get;set;}
    public string Status {get;set;}
    public string Requester {get;set;}
    public DateTime CreatedAt {get;set;}
}
public class DataStore {
    public List<Asset> Assets {get;set;} = new();
    public List<Ticket> Tickets {get;set;} = new();
    public int AssetCounter = 1;
    public int TicketCounter = 1;
}
