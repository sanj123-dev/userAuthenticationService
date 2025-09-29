using Microsoft.EntityFrameworkCore;
using UserAuthenticationAPI.ServicesWireup;
using UserAuthenticationInfrastructure.DBContext;


var builder = WebApplication.CreateBuilder(args);

// get connection string and create connection
var userConnection = builder.Configuration.GetConnectionString("userConnect");
//builder.Services.AddDbContext<UserDbContext>(options => options.UseSqlServer(userConnection));
builder.Services.AddDbContext<UserDbContext>(options =>
    options.UseMySql(userConnection, ServerVersion.AutoDetect(userConnection)));

// registor dependency
builder.Services.RegisterApplicationDependency();
builder.Services.RegisterInfraDependency();

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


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
