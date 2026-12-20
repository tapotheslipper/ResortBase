using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using ResortBase.Data;
using ResortBase.Queries;
using ResortBase.Services;

namespace ResortBase
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.CancelKeyPress += (_, _) => Environment.Exit(0);
            
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")).UseSeeding((context, _) => DbSeed.SeedDb((AppDbContext)context)));

            // Queries
            builder.Services.AddScoped<IAccomodationQueries, AccomodationQueries>();
            builder.Services.AddScoped<IReviewQueries, ReviewQueries>();
            builder.Services.AddScoped<ICallbackQueries, CallbackQueries>();
            builder.Services.AddScoped<ISubscriberQueries, SubscriberQueries>();
            builder.Services.AddScoped<IPromotionQueries, PromotionQueries>();
            builder.Services.AddScoped<IUserQueries, UserQueries>();
            builder.Services.AddScoped<IBookingQueries, BookingQueries>();

            // Services
            builder.Services.AddScoped<IAccomodationService, AccomodationService>();
            builder.Services.AddScoped<IReviewService, ReviewService>();
            builder.Services.AddScoped<ICallbackService, CallbackService>();
            builder.Services.AddScoped<ISubscriberService, SubscriberService>();
            builder.Services.AddScoped<IPromotionService, PromotionService>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IBookingService, BookingService>();
            builder.Services.AddScoped<IProfileService, ProfileService>();

            // Auth cookies
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options => options.LoginPath = "/account/login");

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllers().WithStaticAssets();

            app.Run();
        }
    }
}
