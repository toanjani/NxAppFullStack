using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder( args );

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddTransient<BasicAuthMiddleware>();
builder.Services.AddSwaggerGen( options =>
{
   // Add security definition for Basic Authentication
   options.AddSecurityDefinition( "Basic", new OpenApiSecurityScheme
   {
      Name = "Authorization",
      Type = SecuritySchemeType.Http,
      Scheme = "basic",
      In = ParameterLocation.Header,
      Description = "Enter your username and password in the format: username:password (Base64 encoded)."
   } );

   // Add security requirement for all endpoints
   options.AddSecurityRequirement( new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Basic"
                }
            },
            new string[] {}
        }
    } );
} );

var app = builder.Build();

// Configure the HTTP request pipeline.
if ( app.Environment.IsDevelopment() )
{
   app.UseSwagger();
   app.UseSwaggerUI();
}

app.UseMiddleware<BasicAuthMiddleware>();
app.UseHttpsRedirection();

// Add BasicAuthMiddleware
app.MapGet( "/secure-data", () => "This is secured data." )
.WithName( "secure-data" )
.WithSummary( "Get Secured Data" )
.WithOpenApi();

app.Run();
