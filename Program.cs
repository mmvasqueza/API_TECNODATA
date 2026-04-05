using TECNODATA_API.Dominio;

var builder = WebApplication.CreateBuilder(args);

//Services to the container.

//Con esto .Net ya esta inyectando por medio de la interfaz IPeopelDominio
//de la clase PersonaDominio que tiene el metodo Validate
builder.Services.AddSingleton<IPeopleDominio, PersonaDominio>();
//builder.Services.AddSingleton<IProductoDominio, ProductoDominio>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//se agrego para consumir api desde el fronted sin problemas
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseCors("AllowAll");

app.MapControllers();

app.Run();
