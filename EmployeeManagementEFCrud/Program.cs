using EmployeeManagement.Application.Interface.IService;
using EmployeeManagement.Application.Service;
using EmployeeManagement.Infra;
using EmployeeManagement.Infra.DbContext;
using Galaxy.Domain.Models;
using Galaxy.Infra;
using Galaxy.MultiTenant;
using Galaxy.MultiTenant.DbPlugin;
using Galaxy.Utility;
using Microsoft.Extensions.Caching.Memory;


var builder = WebApplication.CreateBuilder(args);    // this initializes application and let's you register services


builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddMemoryCache();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<BaseRequestProfile>();



builder.Services.AddScoped<ITenantProvider, MultiTenantDbPlugIn>(p =>
    new MultiTenantDbPlugIn(p.GetRequiredService<BaseRequestProfile>(),
        builder.Configuration.GetConfigurationFromDataBaseSettings("DBProvider"),
        builder.Configuration.GetDecryptedConnectionString(),
        p.GetRequiredService<IMemoryCache>())
);

//
builder.Services.AddDbContext<EmployeeDbContext>();
builder.Services.AddScoped<IEmployeeService, ApplicationService>();
builder.Services.RegisterInfrastructure();


// Register caching for commonly used tables
builder.Services.RegisterTableCaching(builder.Configuration.GetConfigurationFromTableCaching("Tables"),
builder.Configuration.GetValue<TimeSpan>("TableCaching:CacheExpirationTime"));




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