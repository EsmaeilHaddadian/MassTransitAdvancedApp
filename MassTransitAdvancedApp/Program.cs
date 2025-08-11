using MassTransit;
using MassTransitAdvancedApp.Consumers;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Compact;
using Serilog.Sinks.Elasticsearch;
using System;

var builder = WebApplication.CreateBuilder(args);
Directory.CreateDirectory("logs");

//Serilog configuration
Log.Logger =new LoggerConfiguration()
    .MinimumLevel.Debug()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("/app/logs/log-.txt", rollingInterval: RollingInterval.Day)
   .WriteTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri("http://host.docker.internal:9200"))
   {
       AutoRegisterTemplate = true,
       IndexFormat = $"masstransit-log-{DateTime.UtcNow:yyyy.MM.dd}",

       //if you using ssl for elastic you must using following code for connect to elastc with username and password
       //ModifyConnectionSettings = conn =>
       //    conn.BasicAuthentication("elastic", "password").ServerCertificateValidationCallback((sender, certificate, chain, errors) => true),
     
           CustomFormatter = new RenderedCompactJsonFormatter()
   })
    .CreateLogger();


builder.Host.UseSerilog();
builder.WebHost.UseUrls("http://+:5000");


builder.Services.AddControllers();

builder.Services.AddMassTransit(x =>
{
    x.SetKebabCaseEndpointNameFormatter();
    // x.AddConsumers(typeof(Program).Assembly);// or
    x.AddConsumer<OrderSubmittedConsumer>();


    // if you want store log in memory use following code  

    //x.UsingInMemory((context, cfg) =>
    //{
    //    cfg.ConfigureEndpoints(context);

    //});


    // if you want manage send and receive use following code for rabbitmq
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("host.docker.internal", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        cfg.ConfigureEndpoints(context);
    });

});

var app = builder.Build();

app.UseRouting();
app.UseAuthorization();

app.MapControllers();

app.Run();
