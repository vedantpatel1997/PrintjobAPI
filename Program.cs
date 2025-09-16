using Azure.Identity;
using Azure.Messaging.ServiceBus;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();

// Read Service Bus settings
var fqNamespace = builder.Configuration["ServiceBus:FullyQualifiedNamespace"];
var queueName = builder.Configuration["ServiceBus:QueueName"];

if (string.IsNullOrWhiteSpace(fqNamespace) || string.IsNullOrWhiteSpace(queueName))
{
    throw new InvalidOperationException("ServiceBus configuration is missing in appsettings.json");
}

// Create ServiceBusClient with DefaultAzureCredential (no secrets)
builder.Services.AddSingleton(_ =>
{
    var credential = new DefaultAzureCredential();
    return new ServiceBusClient(fqNamespace, credential);
});

// Register sender
builder.Services.AddSingleton(sp =>
{
    var client = sp.GetRequiredService<ServiceBusClient>();
    return client.CreateSender(queueName);
});

var app = builder.Build();

// Configure the HTTP request pipeline
app.MapOpenApi();
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
