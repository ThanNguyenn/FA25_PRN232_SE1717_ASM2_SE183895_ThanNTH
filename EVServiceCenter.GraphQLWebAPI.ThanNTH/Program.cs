using EVServiceCenter.GraphQLWebAPI.ThanNTH.GraphQLs;
using EVServiceCenter.Services.ThanNTH;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IServiceProviders, ServiceProviders>();

builder.Services.AddGraphQLServer()
    .AddQueryType<Queries>()
    .BindRuntimeType<DateTime, DateTimeType>();

builder.Services.AddGraphQLServer()
    .AddMutationType<Mutations>()
    .BindRuntimeType<DateTime, DateTimeType>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.UseCors(option => option.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

app.UseRouting().UseEndpoints(endpoints =>
{
    endpoints.MapGraphQL();
});

app.Run();
