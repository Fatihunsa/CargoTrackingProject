using System.Security.Cryptography;
using CargoTracking.Data;
using CargoTracking.Helpers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;


namespace CargoTracking
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Geliştirme ortamında geçerli bir anahtar yoksa geçici bir anahtar üret.
            // Uygulama her yeniden başladığında değişir, eski token'lar geçersiz olur.
            if (builder.Environment.IsDevelopment() && !JwtTokenHelper.HasValidKey(builder.Configuration))
            {
                builder.Configuration["Jwt:Key"] = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
            }

            // Add services to the container.
            
            builder.Services.AddDbContext<AppDataContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddMemoryCache();
            builder.Services.AddSingleton<IPasswordHasher, PasswordHasher>();
            builder.Services.AddSingleton<JwtTokenHelper>();

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        IssuerSigningKey = JwtTokenHelper.GetSigningKey(builder.Configuration)
                    };
                });

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi(options =>
            {
                options.AddDocumentTransformer<BearerSecurityTransformer>();
                options.AddOperationTransformer<BearerSecurityTransformer>();
            });

            var app = builder.Build();

            // Anahtar eksikse ilk istekte değil, açılışta anlaşılır bir hata ver.
            JwtTokenHelper.GetSigningKey(app.Configuration);

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "CargoTracking v1"));

                // Geliştirme ortamında veritabanını oluştur ve eksik migration'ları uygula.
                using var scope = app.Services.CreateScope();
                scope.ServiceProvider.GetRequiredService<AppDataContext>().Database.Migrate();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
