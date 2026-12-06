using Microsoft.AspNetCore.Identity;
using FitnessManagementSystem.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.User.RequireUniqueEmail = true;
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.Configure<SecurityStampValidatorOptions>(options =>
    options.ValidationInterval = TimeSpan.Zero);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    foreach (var role in new[] { "User", "Admin" })
    {
        if (!await roles.RoleExistsAsync(role))
            EnsureSuccess(await roles.CreateAsync(new IdentityRole(role)));
    }

    // Assign User to existing accounts without a role.
    foreach (var user in await users.Users.ToListAsync())
    {
        if ((await users.GetRolesAsync(user)).Count == 0)
            EnsureSuccess(await users.AddToRoleAsync(user, "User"));
    }

    // Bootstrap a new administrator only in Development.
    var email = app.Configuration["AdminSeed:Email"];
    var password = app.Configuration["AdminSeed:Password"];
    if (app.Environment.IsDevelopment() &&
        !string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password))
    {
        var admin = await users.FindByEmailAsync(email);
        if (admin == null)
        {
            admin = new IdentityUser { UserName = email, Email = email };
            EnsureSuccess(await users.CreateAsync(admin, password));
            EnsureSuccess(await users.AddToRoleAsync(admin, "Admin"));
        }
        else if (!await users.IsInRoleAsync(admin, "Admin"))
        {
            throw new InvalidOperationException("AdminSeed email already belongs to a non-admin account. Choose a new email.");
        }
    }
}

static void EnsureSuccess(IdentityResult result)
{
    if (!result.Succeeded)
        throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
}


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.MapRazorPages();

app.Run();
