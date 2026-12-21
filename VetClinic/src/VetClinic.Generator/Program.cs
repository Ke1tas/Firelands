using Grpc.Net.Client;
using VetClinic.Contracts;
using VetClinic.Generator;

var builder = Host.CreateApplicationBuilder(args);

var endpoint = builder.Configuration["Grpc:Endpoint"]
    ?? throw new InvalidOperationException("Укажите Grpc:Endpoint или запустите генератор через VetClinic.AppHost.");

builder.Services
    .AddOptions<GenerationOptions>()
    .BindConfiguration("Generation")
    .Validate(
        options => options.BatchSize is > 0 and <= AppointmentImportLimits.MaxBatchSize,
        $"Generation:BatchSize должен быть от 1 до {AppointmentImportLimits.MaxBatchSize}.")
    .Validate(options => options.IntervalSeconds > 0, "Generation:IntervalSeconds должен быть положительным.")
    .ValidateOnStart();

builder.Services.AddSingleton(_ => GrpcChannel.ForAddress(endpoint));
builder.Services.AddSingleton(provider =>
    new AppointmentImport.AppointmentImportClient(provider.GetRequiredService<GrpcChannel>()));
builder.Services.AddHostedService<AppointmentGenerator>();

await builder.Build().RunAsync();
