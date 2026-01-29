using CommunityCourtOfJustice.API.Service;
using CommunityCourtOfJustice.Application;
using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Identity;

using CommunityCourtOfJustice.Infrastructure;

using CommunityCourtOfJustice.Persistence;

using Microsoft.Extensions.FileProviders;

using Microsoft.OpenApi.Models;

namespace CommunityCourtOfJustice.API

{

    public class Program

    {

        public static void Main(string[] args)

        {

            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container

            builder.Services.AddControllers();
            builder.Services.AddHttpContextAccessor();

            builder.Services.AddInterfaceServices(builder.Configuration);

            // Register ApplicationDbContext

            builder.Services.AddApplicationServices();

            builder.Services.AddInfrastructureServices(builder.Configuration);

            builder.Services.AddIdentityServices(builder.Configuration);
            builder.Services.AddScoped<ILoggedInUserService, LoggedInUserService>();
            builder.Services.AddScoped<IPermissionService, PermissionService>();

            // Swagger configuration

            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(options =>

            {

                options.SwaggerDoc("v1", new OpenApiInfo

                {

                    Title = "Community Court of Justice API",

                    Version = "v1"

                });

            });

            builder.Services.AddCors(options =>

            {

                options.AddDefaultPolicy(policy =>

                {

                    policy.AllowAnyOrigin()

                          .AllowAnyMethod()

                          .AllowAnyHeader();

                });

            });


            var app = builder.Build();

            // Enable static files

            app.UseStaticFiles();

            // Map "Uploads" folder

            app.UseStaticFiles(new StaticFileOptions

            {

                FileProvider = new PhysicalFileProvider(

                    Path.Combine(Directory.GetCurrentDirectory(), "Uploads")),

                RequestPath = "/Uploads"

            });

            // Configure the HTTP request pipeline

            // if (app.Environment.IsDevelopment())

            // {

            app.UseSwagger();

            app.UseSwaggerUI(options =>

            {

                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Community Court of Justice API v1");

            });

            // }

            //app.UseSwagger();

            //app.UseSwaggerUI(options =>

            //{

            //    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Community Court of Justice API v1");

            //});

            app.UseCors();

            app.UseHttpsRedirection();

            // Add authentication and authorization middleware

            app.UseAuthentication();  // For JWT authentication

            app.UseAuthorization();

            // Default route to Swagger UI

            app.MapGet("/", context =>

            {

                context.Response.Redirect("/swagger");

                return Task.CompletedTask;

            });

            // Map controllers

            app.MapControllers();

            // Run the app

            app.Run();

        }

    }

}
