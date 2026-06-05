using TaskStream.Contract.Model.DTO;
using TaskStream.Contract.Repository;
using TaskStream.Contract.Service;
using TaskStream.Contract.Service.RoomsServices;
using TaskStream.Repository.RoomRepository;
using TaskStream.Repository.SqliteDynamicRepository;
using TaskStream.Service.ColumnDataServices;
using TaskStream.Service.RoomsServices;
using TaskStream.Service.TaskService;

var builder = WebApplication.CreateBuilder(args);

string dataName = builder.Configuration.GetConnectionString("SqLiteConnection");
var path = Path.Combine(AppContext.BaseDirectory, dataName);
string connectionString = $"Data Source={path}";
var result = Setup.SetupDatabase(connectionString);

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<IRepository<TaskDTO>>(sp =>
{
    var httpContext = sp.GetRequiredService<IHttpContextAccessor>().HttpContext;
    var roomName = httpContext?.Request.RouteValues["roomName"]?.ToString();

    if (string.IsNullOrWhiteSpace(roomName))
        throw new Exception("roomName n�o foi fornecido na URL.");

    return new TaskSqLiteRepository(roomName);
});

builder.Services.AddScoped<IService<TaskDTO>, TaskService>();


builder.Services.AddScoped<IRepository<ColumnsDataDTO>>(sp =>
{
    var httpContext = sp.GetRequiredService<IHttpContextAccessor>().HttpContext;
    var roomName = httpContext?.Request.RouteValues["roomName"]?.ToString();

    if (string.IsNullOrWhiteSpace(roomName))
        throw new Exception("roomName n�o foi fornecido na URL.");

    return new ColumnSqLiteRepository(roomName);
});

builder.Services.AddScoped<IService<ColumnsDataDTO>, ColumnDataService>();

builder.Services.AddScoped<IRoomRepository, RoomRepository>();
builder.Services.AddScoped<IRoomServices, RoomService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", builder =>
    {
        builder
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("CorsPolicy");

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.Run();
