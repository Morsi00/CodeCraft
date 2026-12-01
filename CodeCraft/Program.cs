

using CodeCraft.Data;
using CodeCraft.Models;
using CodeCraft.Repositories;
using CodeCraft.Services;
using CodeCraft.Services.Admin.Dashboard;
using CodeCraft.UnitOfWork;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace CodeCraft
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
               options.UseSqlServer(
                   builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();



            builder.Services.AddScoped(typeof(GenericRepository_I<>), typeof(GenericRepository_C<>));
            builder.Services.AddScoped(typeof(GenericService_I<>), typeof(GenericService_C<>));

            builder.Services.AddScoped<ProjectRequestRepository_I, ProjectRequestRepository_C>();
            builder.Services.AddScoped<ProjectRequestService_I, ProjectRequestService_C>();

            builder.Services.AddScoped<UnitOfWork_I, UnitOfWork_C>();
            builder.Services.AddScoped<ProjectService_I, ProjectService_C>();
            builder.Services.AddScoped<ServiceService_I, ServiceService_C>();
            builder.Services.AddScoped<TeamMemberService_I, TeamMemberService_C>();
            builder.Services.AddScoped<HomeService_I, HomeService_C>();
            
            builder.Services.AddScoped<IDashboardService, DashboardService>();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi



            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;

            })
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["JWT:ValidIss"],

        ValidateAudience = true,
        ValidAudience = builder.Configuration["JWT:ValidAud"],

        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["JWT:SecritKey"]!)
        ),

        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

            // Add Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseCors("MyPolicy");

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
