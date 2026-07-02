using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SysDesProj.Client;
using SysDesProj.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Add root components and static assets
builder.RootComponents.Add<App>("app");

// Register mock transaction service
builder.Services.AddSingleton<TransactionService>();

await builder.Build().RunAsync();
