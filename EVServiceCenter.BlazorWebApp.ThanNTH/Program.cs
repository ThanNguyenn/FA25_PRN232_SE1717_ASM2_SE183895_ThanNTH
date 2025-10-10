using EVServiceCenter.BlazorWebApp.ThanNTH;
using EVServiceCenter.BlazorWebApp.ThanNTH.GraphQLClients;
using GraphQL.Client.Abstractions;
using GraphQL.Client.Http;
using GraphQL.Client.Serializer.Newtonsoft;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddScoped<GraphQLConsumer>();
builder.Services.AddScoped<IGraphQLClient>(c =>
    new GraphQLHttpClient(builder.Configuration["GraphQLURL"], new NewtonsoftJsonSerializer()));

await builder.Build().RunAsync();
