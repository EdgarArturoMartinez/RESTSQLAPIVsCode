using Microsoft.EntityFrameworkCore;
using RESTSQLAPIVsCode.Data;
using RESTSQLAPIVsCode.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Connection string comes from appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IRESTSQLAPIVsCodeRepository, RESTSQLAPIVsCodeRepository>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

//RESTSQLAPIVsCode

