using Notes.Application;
using Notes.Persistance;
using System.Reflection;
using Notes.Application.Common.Mapping;
using Notes.Application.Interafeces;
using Notes.WebApi.middleware;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;

services.AddAutoMapper(config =>
{
    config.AddProfile(new AssemplyMappingProfile(Assembly.GetExecutingAssembly()));
    config.AddProfile(new AssemplyMappingProfile(typeof(INotesDbContext).Assembly));
});
services.AddApplication(configuration);
services.AddPersistance(configuration);
services.AddControllers();


services.AddCors(options => {
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyHeader();
        policy.AllowAnyMethod();
        policy.AllowAnyOrigin();
    });
});


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<NotesDbContext>();
    DbInitializer.Initialize(dbContext);
}

app.UseCustomExceptionHandler();
app.UseRouting();
app.UseHttpsRedirection();
app.UseCors("AllowAll");

app.MapControllers();

app.Run();
