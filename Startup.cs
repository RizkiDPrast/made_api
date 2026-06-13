using Hangfire;
using Hangfire.MySql;
using Hangfire.Server;
using made_api.Classes;
using made_api.Data;
using made_api.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using NLog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace made_api
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
            Host = Configuration.GetValue<string>("Host");
        }

        public IConfiguration Configuration { get; }
        public static string Host { get; private set; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseMySQL(
                    Configuration.GetConnectionString("DefaultConnection"))
                );
            // options.UseSqlite(
            //     Configuration.GetConnectionString("SqliteConnection")));
            services.AddDefaultIdentity<ApplicationUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false;
                options.SignIn.RequireConfirmedEmail = false;
                options.SignIn.RequireConfirmedPhoneNumber = false;

                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromDays(1);

                options.Password.RequireDigit = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequiredLength = 5;
            })
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>();

            services.ConfigureApplicationCookie(options =>
            {
                options.Events.OnRedirectToAccessDenied = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return Task.CompletedTask;
                };

                options.Events.OnRedirectToLogin = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                };

                // following two are required for cross site origin, also with useCors
                // options.Cookie.SameSite = SameSiteMode.None;
                // options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });

            // services.AddControllersWithViews();
            // services.AddRazorPages();

            services.AddCors(options =>
            {
                options.AddDefaultPolicy(
                builder =>
                {
                    //builder.WithOrigins(
                    //    "http://localhost:8181",
                    //    "http://192.168.8.144:8181"
                    //)
                    builder
                        .AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials()
                    ;
                });
            });

            services.AddSignalR();

            services.AddSingleton<IConnectionManager, ConnectionManager>();
            services.AddTransient<IEmailService, EmailService>();
            services.AddScoped<ExcelManager, ExcelManager>();

            services.AddSpaStaticFiles(
                opt =>
                {
                    opt.RootPath = "Files/spa";
                }
            );

            // ref: https://docs.hangfire.io/en/latest/getting-started/aspnet-core-applications.html
            // Add Hangfire services.
            services.AddHangfire(config =>
            {
                config.UseStorage(
                new MySqlStorage(Configuration.GetConnectionString("QueueConnection"), new MySqlStorageOptions())
            );
            });
            // Add the processing server as IHostedService
            services.AddHangfireServer();

            // #if DEBUG
            //Seed(services).GetAwaiter().GetResult();
            // #endif

            services.AddControllers();
            //services.AddSwaggerGen(c =>
            //{
            //    c.SwaggerDoc("v1", new OpenApiInfo { Title = "made_api", Version = "v1" });
            //});
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILogger<Startup> logger)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                //app.UseSwagger();
                //app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "made_api v1"));
            }

            app.UseStaticFiles();
            app.UseStaticFiles(new StaticFileOptions()
            {
                FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "Files/input")),
                RequestPath = new PathString("/Files/input")
            });

            app.UseSpaStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();
            app.UseMiddleware<RequestOnlineMiddleware>();
            app.UseGlobalExceptionHandler(logger);

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();

                endpoints.MapHub<RoomHub>("/roomHub");
            });

            app.UseHangfireServer();
            app.UseHangfireDashboard();

            RecurringJob.AddOrUpdate<ActivityReporterManager>("DailyActivityReportJob", (m) => m.SendDailyReportActivitiesAsync(), "0 12 * * *", TimeZoneInfo.Local);

            app.UseSpa(spa =>
            {
                // To learn more about options for serving an Angular SPA from ASP.NET Core,
                // see https://go.microsoft.com/fwlink/?linkid=864501

                spa.Options.DefaultPage = "/index.html";
                spa.Options.DefaultPageStaticFileOptions = new StaticFileOptions
                {
                    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(
                    Path.Combine(env.ContentRootPath, "Files/spa")),
                    RequestPath = ""
                };

            });
        }

        private async Task Seed(IServiceCollection services)
        {
            var serviceProvider = services.BuildServiceProvider();
            var RoleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var UserManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var db = serviceProvider.GetRequiredService<ApplicationDbContext>();

            string[] roleNames = C.RoleAll.Split(",");
            IdentityResult roleResult;

            foreach (var roleName in roleNames)
            {
                var roleExist = await RoleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    roleResult = await RoleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            var _user = await UserManager.FindByEmailAsync(Configuration["AppSettings:AdminEmail"]);
            if (_user == null)
            {
                var poweruser = new ApplicationUser
                {
                    UserName = Configuration["AppSettings:AdminName"],
                    Email = Configuration["AppSettings:AdminEmail"],
                    EmailConfirmed = true,
                    RoleName = C.RoleAdmin
                };
                string userPWD = Configuration["AppSettings:AdminPassword"];

                var createPowerUser = await UserManager.CreateAsync(poweruser, userPWD);
                if (createPowerUser.Succeeded)
                {
                    await UserManager.AddToRoleAsync(poweruser, roleNames[0]);

                }
            }
            else
            {
                _user.RoleName = C.RoleAdmin;
            }

            var finance1 = await UserManager.FindByNameAsync("finance1");
            if (finance1 == null)
            {
                finance1 = new ApplicationUser()
                {
                    UserName = "finance1",
                    Email = "finance1",
                    EmailConfirmed = true,
                    RoleName = C.RoleFinance
                };
                string userPWD = Configuration["AppSettings:AdminPassword"];
                var identityResult = await UserManager.CreateAsync(finance1, userPWD);
                if (identityResult.Succeeded)
                {
                    await UserManager.AddToRoleAsync(finance1, C.RoleFinance);
                }
            }
            else
            {
                finance1.RoleName = C.RoleFinance;
            }

            var vet1 = await UserManager.FindByNameAsync("vet1");
            if (vet1 == null)
            {
                vet1 = new ApplicationUser()
                {
                    UserName = "vet1",
                    Email = "vet1",
                    EmailConfirmed = true,
                    RoleName = C.RoleVet
                };
                string userPWD = Configuration["AppSettings:AdminPassword"];
                var identityResult = await UserManager.CreateAsync(vet1, userPWD);
                if (identityResult.Succeeded)
                {
                    await UserManager.AddToRoleAsync(vet1, C.RoleVet);
                }
            }
            else
            {
                vet1.RoleName = C.RoleVet;
            }

            var paramedic1 = await UserManager.FindByNameAsync("paramedic1");
            if (paramedic1 == null)
            {
                paramedic1 = new ApplicationUser()
                {
                    UserName = "paramedic1",
                    Email = "paramedic1",
                    EmailConfirmed = true,
                    RoleName = C.RoleParamedic
                };
                string userPWD = Configuration["AppSettings:AdminPassword"];
                var identityResult = await UserManager.CreateAsync(paramedic1, userPWD);
                if (identityResult.Succeeded)
                {
                    await UserManager.AddToRoleAsync(paramedic1, C.RoleParamedic);
                }
            }
            else
            {
                paramedic1.RoleName = C.RoleParamedic;
            }

            var groomer1 = await UserManager.FindByNameAsync("groomer1");
            if (groomer1 == null)
            {
                groomer1 = new ApplicationUser()
                {
                    UserName = "groomer1",
                    Email = "groomer1",
                    EmailConfirmed = true,
                    RoleName = C.RoleGroomer
                };
                string userPWD = Configuration["AppSettings:AdminPassword"];
                var identityResult = await UserManager.CreateAsync(groomer1, userPWD);
                if (identityResult.Succeeded)
                {
                    await UserManager.AddToRoleAsync(groomer1, C.RoleGroomer);
                }
            }
            else
            {
                groomer1.RoleName = C.RoleGroomer;
            }


            //var _admin1 = await UserManager.Users.Where(x => x.Email == "Fella.managementxpc@gmail.com").FirstOrDefaultAsync();
            //if (_admin1 == null)
            //{
            //    _admin1 = new ApplicationUser
            //    {
            //        UserName = "Fella",
            //        Email = "Fella.managementxpc@gmail.com",
            //        EmailConfirmed = true,
            //        RoleName = C.RoleAdmin
            //    };
            //    string userPWD = Configuration["AppSettings:AdminPassword"];

            //    var createPowerUser = await UserManager.CreateAsync(_admin1, userPWD);
            //    if (createPowerUser.Succeeded)
            //    {
            //        await UserManager.AddToRoleAsync(_admin1, roleNames[0]);
            //    }
            //}

            //var _admin2 = await UserManager.Users.Where(x => x.Email == "xingpet@gmail.com").FirstOrDefaultAsync();
            //if (_admin2 == null)
            //{
            //    _admin2 = new ApplicationUser
            //    {
            //        UserName = "XingPet",
            //        Email = "xingpet@gmail.com",
            //        EmailConfirmed = true,
            //        RoleName = C.RoleAdmin
            //    };
            //    string userPWD = Configuration["AppSettings:AdminPassword"];

            //    var createPowerUser = await UserManager.CreateAsync(_admin2, userPWD);
            //    if (createPowerUser.Succeeded)
            //    {
            //        await UserManager.AddToRoleAsync(_admin2, roleNames[0]);
            //    }
            //}

            //var config = db.Configuration.FirstOrDefault();
            //if (config == null)
            //{
            //    config = new Configuration()
            //    {
            //        FormCutiStaff_Party1Id = _admin1.Id,
            //        FormCutiStaff_Party2Id = _admin2.Id
            //    };
            //    db.Configuration.Add(config);
            //    await db.SaveChangesAsync();
            //}

            // var clientsCount = db.Client.Count();
            // if (clientsCount < 25)
            // {
            //     var clients = new List<Client>();
            //     for (int i = 0; i < 100; i++)
            //     {
            //         clients.Add(
            //             new Client()
            //             {
            //                 Code = $"Code ${i}",
            //                 Name = $"Name ${i}",
            //                 IcNumber = $"IcNumber ${i}",
            //             }
            //         );
            //     }
            //     await db.Client.AddRangeAsync(clients);
            //     await db.SaveChangesAsync();
            // }

        }
    }
}
