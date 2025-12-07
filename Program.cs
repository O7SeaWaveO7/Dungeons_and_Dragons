using D_DWeb.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Serilog;
using D_DWeb.Data.Entities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Dutch_Treat.Data.Repositories.Helpers;
using D_DWeb.Data.Repositories.Helpers;


namespace D_DWeb
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            //configuration serilog 
            Log.Logger = new LoggerConfiguration()
               .WriteTo.Console()
               .CreateLogger();

            try
            {
                Log.Information("Starting web application");

                var builder = WebApplication.CreateBuilder(args);

                // Add services to the container.
                var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
                builder.Services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseSqlServer(connectionString)
                    .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));

                builder.Services.AddSerilog(); //call will redirect all log events through your Serilog pipeline

                //Add support to logging with SERILOG/ configure serilog
                builder.Host.UseSerilog((context, configuration) =>
                    configuration.ReadFrom.Configuration(context.Configuration));

                builder.Services.AddDatabaseDeveloperPageExceptionFilter();

                //This is the configuration for token and valiation parameters
                //var tokenValidationParameters = new TokenValidationParameters()
                //{
                //    ValidateIssuerSigningKey = true,
                //    IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(builder.Configuration["JWT:Secret"])),
                //    ValidateIssuer = true,
                //    ValidIssuer = builder.Configuration["JWT:Issuer"],
                //    ValidateAudience = true,
                //    ValidAudience = builder.Configuration["JWT:Issuer"],
                //    ValidateLifetime = true,
                //    ClockSkew = TimeSpan.Zero
                //};
                //builder.Services.AddSingleton(tokenValidationParameters);

                builder.Services.AddTransient<DnDSeeder>();

                builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
                builder.Services.AddScoped<IRepositoryProvider, RepositoryProvider>();

                builder.Services.AddHttpClient();

                builder.Services.AddIdentity<ApplicationUser, IdentityRole<int>>(options => options.SignIn.RequireConfirmedAccount = true)
                    .AddEntityFrameworkStores<ApplicationDbContext>()
                    .AddDefaultUI()
                    .AddDefaultTokenProviders();

                // Configure cookie settings for "Stay Logged In" functionality
                builder.Services.ConfigureApplicationCookie(options =>
                {
                    // Cookie expires after 30 days of inactivity
                    options.ExpireTimeSpan = TimeSpan.FromDays(30);

                    options.SlidingExpiration = true;

                    options.Cookie.HttpOnly = true;
                    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                    options.Cookie.SameSite = SameSiteMode.Lax;

                    options.LoginPath = "/Identity/Account/Login";
                    options.LogoutPath = "/Identity/Account/Logout";
                    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
                });

                //add the jwt authnentication 
                //builder.Services.AddAuthentication(options =>
                //{
                //    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                //    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                //    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                //})
                //.AddJwtBearer(options =>
                //{
                //    options.SaveToken = true;
                //    options.RequireHttpsMetadata = false;
                //    options.TokenValidationParameters = tokenValidationParameters;
                //});

                builder.Services.AddControllersWithViews();

                var app = builder.Build();

                await RunSeeding(app);

                // Configure the HTTP request pipeline.
                if (app.Environment.IsDevelopment())
                {
                    app.UseMigrationsEndPoint();
                }
                else
                {
                    app.UseExceptionHandler("/Home/Error");
                    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                    app.UseHsts();
                }

                //Add support to logging request with SERILOG/ enable Serilog request logging
                app.UseSerilogRequestLogging();

                app.UseHttpsRedirection();
                app.UseStaticFiles();

                app.UseRouting();

                // IMPORTANT: Authentication must come before Authorization
                app.UseAuthentication();
                app.UseAuthorization();

                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
                app.MapRazorPages();

                app.Run();

            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Application terminated unexpectedly");
            }
            finally
            {
                Log.CloseAndFlush();
            }

        }

        private static async Task RunSeeding(IHost host)
        {
            var scopeFactory = host.Services.GetService<IServiceScopeFactory>();

            using (var scope = scopeFactory.CreateScope())
            {
                var seeder = scope.ServiceProvider.GetService<DnDSeeder>();
                await seeder.Seed();
            }
        }
    }
}