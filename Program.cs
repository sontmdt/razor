using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Razor9.Models;
using Razor9.Sercurity.Requirements;
using Razor9.Services;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;
// Add services to the container.

builder.Services.AddOptions();
var mailSetting = configuration.GetSection("MailSettings");
builder.Services.Configure<MailSettings>(mailSetting);
builder.Services.AddSingleton<IEmailSender, SendMailService>();

builder.Services.AddDbContext<MyBlogContext>(options =>
{
    string connectionString = configuration.GetConnectionString("MyBlogContext");
    options.UseSqlServer(connectionString);
});
builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<MyBlogContext>()
    .AddDefaultTokenProviders();

//builder.Services.AddDefaultIdentity<AppUser>()
//    .AddEntityFrameworkStores<MyBlogContext>()
//    .AddDefaultTokenProviders();
builder.Services.Configure<IdentityOptions>(options => {
    // Thiết lập về Password
    options.Password.RequireDigit = false; // Không bắt phải có số
    options.Password.RequireLowercase = false; // Không bắt phải có chữ thường
    options.Password.RequireNonAlphanumeric = false; // Không bắt ký tự đặc biệt
    options.Password.RequireUppercase = false; // Không bắt buộc chữ in
    options.Password.RequiredLength = 3; // Số ký tự tối thiểu của password
    options.Password.RequiredUniqueChars = 1; // Số ký tự riêng biệt

    // Cấu hình Lockout - khóa user
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5); // Khóa 5 phút
    options.Lockout.MaxFailedAccessAttempts = 3; // Thất bại 3 lần thì khóa
    options.Lockout.AllowedForNewUsers = true;

    // Cấu hình về User.
    options.User.AllowedUserNameCharacters = // các ký tự đặt tên user
        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = true;  // Email là duy nhất

    // Cấu hình đăng nhập.
    options.SignIn.RequireConfirmedEmail = true;            // Cấu hình xác thực địa chỉ email (email phải tồn tại)
    options.SignIn.RequireConfirmedPhoneNumber = false;     // Xác thực số điện thoại
    options.SignIn.RequireConfirmedAccount = true;
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Login";
    options.LogoutPath = "/Logout";
    options.AccessDeniedPath = "/khongduoctruycap.html";
});
builder.Services.AddAuthentication()
    .AddGoogle(options =>
    {
        var gConfig = configuration.GetSection("Authentication:Google");
        options.ClientId = gConfig["ClientId"];
        options.ClientSecret = gConfig["ClientSecret"];
        options.CallbackPath = "/dang_nhap_tu_google"; //https://localhost:5001/dang_nhap_tu_google
    })
    .AddFacebook(options =>
    {
        var gConfig = configuration.GetSection("Authentication:Facebook");
        options.AppId = gConfig["AppId"];
        options.AppSecret = gConfig["AppSecret"];
        options.CallbackPath = "/dang_nhap_tu_facebook"; //https://localhost:5001/dang_nhap_tu_facebook
    })
    //.AddTwitter()
    //.AddMicrosoftAccount()
    ;

builder.Services.AddSingleton<IdentityErrorDescriber, AddIdentityErrorDescriber>();
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AllowEditRole", policyBuilder =>
    {
        //Dieu kien cua policy
        policyBuilder.RequireAuthenticatedUser();
        //policyBuilder.RequireRole("Admin");
        //policyBuilder.RequireRole("Editor");
        policyBuilder.RequireClaim("canedit", "user");
    });
    options.AddPolicy("InGenZ", policyBuilder =>
    {
        policyBuilder.RequireAuthenticatedUser();
        policyBuilder.Requirements.Add(new GenZRequirement());
    });
    options.AddPolicy("ShowAdminMenu", policyBuilder =>
    {
        policyBuilder.RequireRole("Admin");
    });
    options.AddPolicy("CanUpdateArticle", policyBuilder =>
    {
        policyBuilder.Requirements.Add(new ArticleUpdateRequirement());
    });

});
builder.Services.AddTransient<IAuthorizationHandler, AppAuthorizationHandler>();

builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
