using MATORIN_Core_API.Handler;
using MATORIN_Core_API.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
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
                    Configuration.GetConnectionString("TestDBDatabase")));

            services.AddDbContext<KvorumContext>(options =>
                options.UseSqlServer(
                    Configuration.GetConnectionString("KvorumDatabase")));

            services.AddControllers().AddJsonOptions(options =>
            {
                // Что бы имена полей не менялись на маленькие буквы.
                options.JsonSerializerOptions.PropertyNamingPolicy = null;
            });

            // Регистрируем Swagger
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "MATORIN_Core_API", Version = "v1" });
                c.SwaggerDoc("v2", new OpenApiInfo { Title = "MATORIN_Core_API", Version = "v2" });
                c.IncludeXmlComments(GetXmlCommentsPath());

                //Авторизация swaggerUI

                c.AddSecurityDefinition("basic", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "basic",
                    In = ParameterLocation.Header,
                    Description = "Basic Authorization header using the Bearer scheme."
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                          new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "basic"
                                }
                            },
                            new string[] {}
                    }
                });


            });

            services.AddAuthentication("BasicAuthentication")
                .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>("BasicAuthentication", null);

          

            services.AddApiVersioning(o => {
                o.ReportApiVersions = true;
                o.AssumeDefaultVersionWhenUnspecified = true;
                o.DefaultApiVersion = new ApiVersion(1, 0); });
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
            }

            // app.UseHttpsRedirection();

            

            app.UseSwagger();

            app.UseSwaggerUI(c =>
            {
                //string swaggerJsonBasePath = string.IsNullOrWhiteSpace(c.RoutePrefix) ? "." : "..";
                c.SwaggerEndpoint("/CoreAPI/swagger/v1/swagger.json", "My API V1");
                c.SwaggerEndpoint("/CoreAPI/swagger/v2/swagger.json", "My API V2");
                // c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
                c.RoutePrefix = string.Empty;               

            });

            

            app.UseRouting();
                      
            app.UseAuthentication();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

           
        }
    }
}
