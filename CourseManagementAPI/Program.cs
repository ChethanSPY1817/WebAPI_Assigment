using CourseManagementAPI.Data;
using CourseManagementAPI.Mappings;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuration
builder.Services.AddDbContext<UniversityDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories & UnitOfWork
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Singleton Logger
builder.Services.AddSingleton<ILoggerService, LoggerService>();

// Filters
builder.Services.AddScoped<LoggingActionFilter>();

builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddControllers(options =>
{
    // register filter globally (it resolves LoggingActionFilter via DI)
    options.Filters.AddService<LoggingActionFilter>();
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
