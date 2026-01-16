using Autofac;
using Autofac.Extensions.DependencyInjection;
using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Model.Other;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using SqlSugar;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using WebAPI.Config;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "ScheduleSystem.Admin.API", Version = "v1" });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "������token���ݣ�Bearer xxxxxx��",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },Array.Empty<string>()
        }
    });
    options.SchemaFilter<DefaultValueSchemaFilter>();
});

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(container =>
{
    container.RegisterModule(new AutofacModuleRegister());
    container.Register<ISqlSugarClient>(context =>
    {
        SqlSugarClient db = new SqlSugarClient(new ConnectionConfig()
        {
            DbType = DbType.Oracle,
            IsAutoCloseConnection = true,
            ConnectionString = builder.Configuration.GetConnectionString("conn")
        });
        return db;
    });
});

builder.Services.AddAutoMapper((serviceProvider, cfg) =>
{
    cfg.ConstructServicesUsing(serviceProvider.GetService);
}, typeof(AutoMapperConfigs).Assembly);

builder.Services.Configure<JWTTokenOptions>(builder.Configuration.GetSection("JWTTokenOptions"));


#region JWT��֤����
{
    JWTTokenOptions tokenOptions = new JWTTokenOptions();
    builder.Configuration.Bind("JWTTokenOptions", tokenOptions);

    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        // 在 Program.cs 中修改 JWT 配置
        // Program.cs
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidAudience = tokenOptions.Audience,
            ValidIssuer = tokenOptions.Issuer,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenOptions.SecurityKey)),
            // 确保时钟偏差设置合理
            ClockSkew = TimeSpan.Zero,

            // 确保使用标准的Claim类型映射
            NameClaimType = ClaimTypes.NameIdentifier,
            RoleClaimType = ClaimTypes.Role,

            // 添加以下配置以确保Claims正确映射
            SaveSigninToken = false,
            RequireExpirationTime = true,
            ValidateActor = false
        };
        // Program.cs
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = context =>
            {
                Console.WriteLine("Token验证成功");
                Console.WriteLine($"Principal Identity Name: {context.Principal.Identity.Name}");
                Console.WriteLine("验证后的Claims:");
                foreach (var claim in context.Principal.Claims)
                {
                    Console.WriteLine($"Type: {claim.Type}, Value: {claim.Value}");
                }
                return Task.CompletedTask;
            },
            OnAuthenticationFailed = context =>
            {
                Console.WriteLine($"认证失败: {context.Exception.Message}");
                Console.WriteLine($"异常类型: {context.Exception.GetType().Name}");
                return Task.CompletedTask;
            }
        };
    });


    builder.Services.AddAuthorization(options =>
    {
        options.DefaultPolicy = new AuthorizationPolicyBuilder()
            .RequireAssertion(context => true)
            .Build();
    });
}
#endregion

builder.Services.AddControllers().AddNewtonsoftJson(options =>
{
    options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
    options.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
    options.SerializerSettings.ContractResolver = new DefaultContractResolver();
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalNetwork",
        policy =>
        {
            policy.AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials()
                  .SetIsOriginAllowed(origin =>
                  {
                      if (origin == null ||
                          origin.Contains("localhost") ||
                          origin.Contains("127.0.0.1"))
                      {
                          return true;
                      }

                      var uri = new Uri(origin);
                      var host = uri.Host;
                      if (System.Net.IPAddress.TryParse(host, out var ipAddress))
                      {
                          if (ipAddress.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                          {
                              var bytes = ipAddress.GetAddressBytes();

                              // 192.168.x.x
                              if (bytes[0] == 192 && bytes[1] == 168) return true;
                              // 10.x.x.x
                              if (bytes[0] == 10) return true;
                              // 172.16-31.x.x
                              if (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) return true;
                          }
                      }

                      return false;
                  });
        });
});

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowLocalNetwork"); 
app.UseAuthentication();  
app.UseAuthorization();  
app.MapControllers();

app.Run();