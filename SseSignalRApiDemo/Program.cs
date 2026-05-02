using Microsoft.AspNetCore.Http.HttpResults;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.SignalR;
using System.Text;

var builder = WebApplication.CreateSlimBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddSignalR();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

//Basit in-memory event kaynağı

var subscribers = new List<HttpResponse>();

//SSE endpoint
app.MapGet("/sse", async (HttpContext ctx) =>
{
    ctx.Response.Headers.Add("Content-Type", "text/event-stream");
    ctx.Response.Headers.Add("Cache-Control", "no-cache");

    subscribers.Add(ctx.Response);

    try
    {
        //bağlantıyı açık tut
        await Task.Delay(Timeout.Infinite, ctx.RequestAborted);
    }
    catch (Exception ex)
    {

        subscribers.Remove(ctx.Response);
    }
});

//Event publish endpoint
app.MapPost("/publish", async (string message, IHubContext<ChatHub> hub) =>
{
    var data = $"data : {message}\n\n";
    var buffer = Encoding.UTF8.GetBytes(data);
    //SSE clientlara gönder
    foreach (var sub in subscribers.ToList())
    {
        await sub.Body.WriteAsync(buffer, 0, buffer.Length);
        await sub.Body.FlushAsync();
    }


    //Signal clientlara gönder
    await hub.Clients.All.SendAsync("receive", message);

    return Results.Ok();


});


//Signal R Hub
app.MapHub<ChatHub>("/hub");



if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

Todo[] sampleTodos =
[
    new(1, "Walk the dog"),
    new(2, "Do the dishes", DateOnly.FromDateTime(DateTime.Now)),
    new(3, "Do the laundry", DateOnly.FromDateTime(DateTime.Now.AddDays(1))),
    new(4, "Clean the bathroom"),
    new(5, "Clean the car", DateOnly.FromDateTime(DateTime.Now.AddDays(2)))
];

var todosApi = app.MapGroup("/todos");
todosApi.MapGet("/", () => sampleTodos)
        .WithName("GetTodos");

todosApi.MapGet("/{id}", Results<Ok<Todo>, NotFound> (int id) =>
    sampleTodos.FirstOrDefault(a => a.Id == id) is { } todo
        ? TypedResults.Ok(todo)
        : TypedResults.NotFound())
    .WithName("GetTodoById");

app.MapDefaultEndpoints();

app.Run();

public record Todo(int Id, string? Title, DateOnly? DueBy = null, bool IsComplete = false);

[JsonSerializable(typeof(Todo[]))]
internal partial class AppJsonSerializerContext : JsonSerializerContext
{

}

public class ChatHub : Hub
{

}
