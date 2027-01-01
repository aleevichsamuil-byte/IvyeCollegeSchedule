using System.Text.Json.Serialization;
using Microsoft.Extensions.FileProviders;
using IvyeCollegeSchedule.Repositories;
using IvyeCollegeSchedule.Services;

var builder = WebApplication.CreateBuilder(args);

// Добавляем поддержку контроллеров REST API и настраиваем сериализацию перечислений (Пн–Пт, Theory) в виде строк
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Подключаем генератор интерактивной документации Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Регистрируем репозитории как Singleton (единый экземпляр для потокобезопасной блокировки JSON-файлов)
builder.Services.AddSingleton<IScheduleRepository>(new JsonScheduleRepository("Data/schedule.json"));
builder.Services.AddSingleton<IDirectoryRepository>(new JsonDirectoryRepository("Data/directory.json"));

// Регистрируем сервисы бизнес-логики (Dependency Injection)
builder.Services.AddScoped<IScheduleService, ScheduleService>();
builder.Services.AddScoped<IDirectoryService, DirectoryService>();

var app = builder.Build();

// Включаем интерфейс Swagger для тестирования эндпоинтов REST API
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Настраиваем раздачу статических файлов веб-интерфейса из папки UI/
var uiPath = Path.Combine(builder.Environment.ContentRootPath, "UI");
if (!Directory.Exists(uiPath))
    Directory.CreateDirectory(uiPath);

app.UseDefaultFiles(new DefaultFilesOptions
{
    FileProvider = new PhysicalFileProvider(uiPath)
});
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uiPath)
});

app.UseAuthorization();

// Подключаем маршруты контроллеров
app.MapControllers();

app.Run();
