using MatBlazor;
using Microsoft.AspNet.OData.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Linq;
using VesuviusApp.Server.Data;
using VesuviusApp.Server.Hubs;
using VesuviusApp.Server.Services;

namespace VesuviusApp.Server
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<FormOptions>(x =>
            {
                x.ValueLengthLimit = int.MaxValue;
                x.MultipartBodyLengthLimit = int.MaxValue;
                x.MultipartHeadersLengthLimit = int.MaxValue;
            });

            services.Configure<KestrelServerOptions>(options =>
            {
                options.Limits.MaxRequestBodySize = int.MaxValue;
            });

            services.Configure<IISServerOptions>(options =>
            {
                options.MaxRequestBodySize = int.MaxValue;
            });


            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    Configuration.GetConnectionString("DefaultConnection")));

            services.AddDatabaseDeveloperPageExceptionFilter();

            //services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
            //    .AddEntityFrameworkStores<AppDbContext>();

            //services.AddIdentityServer()
            //    .AddApiAuthorization<ApplicationUser, AppDbContext>();

            //services.AddAuthentication()
            //    .AddIdentityServerJwt();

            //Bryan - 08/03/21 - 
            services.AddSignalR();

            services.AddResponseCompression(opts =>
            {
                opts.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
                    new[] { "application/octet-stream" });
            });

            //services.AddTransient<IBoxService, BoxService>();
            //services.AddTransient<IValidatePartNumber, ValidatePartNumber>();

            //services.AddControllersWithViews()
            //    .AddFluentValidation(configuration => configuration.RegisterValidatorsFromAssemblyContaining<LotOrderValidator>());
            services.AddControllersWithViews(options => options.MaxIAsyncEnumerableBufferLimit = int.MaxValue);//se aumento el tamñano del buffer para poder extraer mas registros de la base de datos Limite por defecto:8192
            services.AddRazorPages();

            //services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            //            services.AddEntityFrameworkSqlServer();

            services.AddOData();
            services.AddRouting();

            //Bryan 29/03/2021 - Añadido MatBlazor
            services.AddMatBlazor();

            //Bryan 08/03/2021 - Inicio - GrpcSerial
            services.AddSingleton<SerialPortManager>();
            services.AddTransient<StreamManager>();

            services.AddCors(o => o.AddPolicy("AllowAll", builder =>
            {
                builder.AllowAnyOrigin()
                       .AllowAnyMethod()
                       .AllowAnyHeader()
                       .WithExposedHeaders("Grpc-Status", "Grpc-Message", "Grpc-Encoding", "Grpc-Accept-Encoding")
                       .SetPreflightMaxAge(TimeSpan.FromSeconds(1728000));
            }));
            //Bryan - Fin




        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UsePathBase(Configuration["PathBase"]);

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseMigrationsEndPoint();
                app.UseWebAssemblyDebugging();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.UseDeveloperExceptionPage();
            app.UseResponseCompression();
            app.UseHttpsRedirection();
            app.UseBlazorFrameworkFiles();
            app.UseStaticFiles();

            app.UseRouting();

            //app.UseIdentityServer();
            //app.UseAuthentication();
            //app.UseAuthorization();

            //app.UseCors(policy =>
            //   //Bryan - 17/03/2021 - agregar aquí las url de los servicios fuera del dominio y puerto
            //   policy.WithOrigins("https://localhost:44389", "http://localhost:5000", "https://localhost:5001", "http://localhost:8080", "http://localhost:8080/basichttp", "http://localhost:82/", "http://localhost:52482/", "https://localhost:44362/"
            //   , "http://localhost:88", "http://localhost:89", "http://10.5.12.89:89", "http://10.5.12.48:89")
            //   //policy.AllowAnyOrigin()    
            //   .AllowAnyMethod()
            //   //.WithHeaders(HeaderNames.ContentType, HeaderNames.Authorization, "SOAPAction")
            //   .AllowAnyHeader()
            //   .AllowCredentials());

            app.UseCors("AllowAll");

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapRazorPages();
                endpoints.MapControllers();
                endpoints.Select().Expand().Filter().Count().OrderBy().MaxTop(100);
                endpoints.MapODataRoute("odata", "odata", AppEdmModel.GetModel());
                endpoints.MapFallbackToFile("index.html");
                endpoints.MapHub<ChatHub>("/ChatHub");
                endpoints.MapHub<StreamHub>("/StreamHub");
                endpoints.MapHub<SerialPortHub>("/SerialPortHub");

            });



        }
    }
}
