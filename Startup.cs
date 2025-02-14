using MATORIN_Core_API.GraphQL;
using MATORIN_Core_API.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System;

namespace MATORIN_Core_API
{
    public class Startup
    {
        

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
            
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
             



            services.AddControllers();




            services.AddDbContext<TestDBContext>(options =>
            options.UseSqlServer(
                Configuration.GetConnectionString("TestDBDatabase") , sqlServerOptions => sqlServerOptions.CommandTimeout(60)));

           


            //Терминалы
            services.AddHttpClient("Terminal", c =>
            {
                c.BaseAddress = new Uri("http://172.20.20.30:8080");
               
            });

            //Пропуск Охрана

            services.AddHttpClient("Pass", c =>
            {
                c.BaseAddress = new Uri("https://gkm.upravbot.ru/ProjectApi/Request_Fili/");

            });


            //Tinkoff
            services.AddHttpClient("Tinkoff", c =>
            {
                c.BaseAddress = new Uri("https://securepay.tinkoff.ru/v2/");

            });

            //_________________________________________________

            services.AddDbContext<KvorumContext>(options =>
                options.UseSqlServer(
                    Configuration.GetConnectionString("KvorumDatabase"), sqlServerOptions => sqlServerOptions.CommandTimeout(60)));


            services.AddDbContext<ApplicationDbContext>(options =>
               options.UseSqlServer(
                   Configuration.GetConnectionString("appdbDatabase")));

            services.AddDefaultIdentity<ApplicationUser>(options =>
        options.SignIn.RequireConfirmedAccount = false)
               .AddEntityFrameworkStores<ApplicationDbContext>();



            services.AddControllers().AddJsonOptions(options =>
            {
                // Что бы имена полей не менялись на маленькие буквы.
                options.JsonSerializerOptions.PropertyNamingPolicy = null;
            });

            // Регистрируем Swagger
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "УправБот", Version = "v1" });
                c.SwaggerDoc("v2", new OpenApiInfo { Title = "УправБот", Version = "v2" });
                c.IncludeXmlComments(GetXmlCommentsPath());
              
                //Авторизация swaggerUI

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    In = ParameterLocation.Header,
                    Description = "JWT Authorization header using the Bearer scheme (Example: 'Bearer 12345abcdef')"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                          new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "Bearer"
                                }
                            },
                            new string[] {}
                    }
                });


            });


            //Basic авторизация
            //  services.AddAuthentication("BasicAuthentication")
            // .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>("BasicAuthentication", null);




           




            //IdentityServer авторизация

            services.AddAuthentication("Bearer")
              .AddJwtBearer("Bearer", options =>
              {
                  options.Authority = "https://upravbot.ru/IDS4";// поменять как будет сертификат на https => https://upravbot.ru/IDS4
                 // options.RequireHttpsMetadata = false; // закоментить когда будет сертификат
                  
                  options.TokenValidationParameters = new TokenValidationParameters
                  {
                      ValidateAudience = false,
                    

                  };

                  

                  // options.Audience = "apiCore";
              });





            services.AddAuthorization(options =>
            {
                options.AddPolicy("ApiScope", policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireClaim("scope", "apiCore");
                    policy.RequireClaim("trr", "125800");

                });
            });

            



            services.AddApiVersioning(o => {
                o.ReportApiVersions = true;
                o.AssumeDefaultVersionWhenUnspecified = true;
                o.DefaultApiVersion = new ApiVersion(1, 0); });

            //GraphQL

            //    services.AddGraphQLServer()
            //.AddQueryType<Query>();

           
          
            


        }


        

        //Комментарии к swagger
        private static string GetXmlCommentsPath()
        {
            return String.Format(@"{0}\MATORIN_Core_API.xml", AppDomain.CurrentDomain.BaseDirectory);
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {


           

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();

                Microsoft.IdentityModel.Logging.IdentityModelEventSource.ShowPII = true;

            }

            // app.UseHttpsRedirection();

            

            app.UseSwagger();

            app.UseSwaggerUI(c =>
            {
               
                //string swaggerJsonBasePath = string.IsNullOrWhiteSpace(c.RoutePrefix) ? "." : "..";
                c.SwaggerEndpoint("./swagger/v1/swagger.json", "API V1");
                c.SwaggerEndpoint("./swagger/v2/swagger.json", "API V2");
                // c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
                c.RoutePrefix = string.Empty; 


            });

            

            app.UseRouting();
                      
            app.UseAuthentication();

            app.UseAuthorization();

            app.UseCors(builder =>
            {
                builder.AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials()
                .WithOrigins("https://localhost:5001", "https://localhost:5002" , "https://images.upravbot.ru");


            });

            app.Use(async (context, next) => {
                context.Request.EnableBuffering();
                await next();
            });

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            //app.UseEndpoints(endpoints =>
            //{
            //    endpoints.MapGraphQL("/graphql");
            //});


        }
    }
}
