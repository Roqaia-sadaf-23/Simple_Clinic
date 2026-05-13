using Aspose.Email.Calendar;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Simple_Clinic.Authorization;
using Simple_ClinicBL.Services.Appointmentservice;
using Simple_ClinicBL.Services.Auth;
using Simple_ClinicBL.Services.Doctorservice;
using Simple_ClinicBL.Services.Patientservice;
using Simple_ClinicBL.Services.Payment;
using Simple_ClinicBL.Services.user;
using Simple_ClinicDL.Classes;
using Simple_ClinicDL.Fature;
using Simple_ClinicDL.Interfaces;
using System.Text;

namespace Simple_Clinic
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
         .AddJwtBearer(options =>
         {
             // TokenValidationParameters define how incoming JWTs will be validated.
             options.TokenValidationParameters = new TokenValidationParameters
             {
                 // Ensures the token was issued by a trusted issuer.
                 ValidateIssuer = true,


                 // Ensures the token is intended for this API (audience check).
                 ValidateAudience = true,


                 // Ensures the token has not expired.
                 ValidateLifetime = true,


                 // Ensures the token signature is valid and was signed by the API.
                 ValidateIssuerSigningKey = true,


                 // The expected issuer value (must match the issuer used when creating the JWT).
                 ValidIssuer = "StudentApi",


                 // The expected audience value (must match the audience used when creating the JWT).
                 ValidAudience = "StudentApiUsers",


                 // The secret key used to validate the JWT signature.
                 // This must be the same key used when generating the token.
                 IssuerSigningKey = new SymmetricSecurityKey(
                     Encoding.UTF8.GetBytes("THIS_IS_A_VERY_SECRET_KEY_123456"))
             };
         });
            // Add services to the container.
            builder.Services.AddControllers();

            // Swagger
            builder.Services.AddEndpointsApiExplorer();

            //   builder.Services.AddSwaggerGen();

            builder.Services.AddSwaggerGen(options =>
             {
                 // ===============================
                 // 1) Define the JWT Bearer security scheme
                 // ===============================
                 //
                 // This tells Swagger that our API uses JWT Bearer authentication
                 // through the HTTP Authorization header.
                 options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                 {
                     // The name of the HTTP header where the token will be sent.
                     Name = "Authorization",


                     // Indicates this is an HTTP authentication scheme.
                     Type = SecuritySchemeType.Http,


                     // Specifies the authentication scheme name.
                     // Must be exactly "Bearer" for JWT Bearer tokens.
                     Scheme = "Bearer",


                     // Optional metadata to describe the token format.
                     BearerFormat = "JWT",


                     // Specifies that the token is sent in the request header.
                     In = ParameterLocation.Header,


                     // Text shown in Swagger UI to guide the user.
                     Description = "Enter: Bearer {your JWT token}"
                 });


                 // ===============================
                 // 2) Require the Bearer scheme for secured endpoints
                 // ===============================
                 //
                 // This tells Swagger that endpoints protected by [Authorize]
                 // require the Bearer token defined above.
                 options.AddSecurityRequirement(new OpenApiSecurityRequirement
     {
        {
            new OpenApiSecurityScheme
            {
                // Reference the previously defined "Bearer" security scheme.
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },


            // No scopes are required for JWT Bearer authentication.
            // This array is empty because JWT does not use OAuth scopes here.
            new string[] {}
        }
     });
             });


            // Database
            builder.Services.AddDbContext<AppDBContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("constr")));

            // Data Layer
            builder.Services.AddScoped<UsersData>();

            // Business Layer
            builder.Services.AddScoped<UserService>();
            // Doctor
            builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            //patient
            builder.Services.AddScoped<IPatientRepository, PatientRepository>();
            builder.Services.AddScoped<IPatientService, PatientService>();
            // Appointment
            builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            builder.Services.AddScoped<IAppointmentService, AppointmentService>();

            //pament
            builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
            builder.Services.AddScoped<IPaymentService, PaymentService>();
            //Auth
            builder.Services.AddScoped<IAuthService, AuthService>();
          builder.Services.AddScoped<ILogin, LoginData>();

            builder.Services.AddSingleton<IAuthorizationHandler, EmployeeOwnerOrAdminHandler>();
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("OwnerOrAdmin", policy =>
                    policy.Requirements.Add(new EmployeeOwnerOrAdminRequirement()));
            });



            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}