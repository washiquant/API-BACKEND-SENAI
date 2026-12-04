using EscolaAPI.Contexts;
using EscolaAPI.Interfaces;
using EscolaAPI.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;



// Add services to the container.


//Cria o "Construtor" da aplicacao.
//Ler o appsetting.json
//e prepara a lista de servicos que a API

var builder = WebApplication.CreateBuilder(args);

//PARTE 1 - REGISTRAR OS SERVICOS ( O QUE API VAI TER DE DISPONIVEL)

//HABILITA O USO DE CONTROLLER NA API
builder.Services.AddControllers(o =>
    o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);

//REGISTRA O ESCOLACONTEXT (A "PONTE" COM O BANCO) PARA A API PODER USA-LO
builder.Services.AddDbContext<EscolaContext>(options =>

    options.UseSqlServer(builder.Configuration.GetConnectionString("Escola")));

builder.Services.AddScoped<ICursoRepsitory, CursoRepository>();

builder.Services.AddSwaggerGen(options =>
{
    // Diz ao Swagger que a API usa token Bearer (JWT)
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Cole só o token (sem a palavra Bearer)"
    });
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Chave"]!)),
            RoleClaimType = "tipo"
        };
    });


var app = builder.Build();
//VERIFICA SE O AMBIENTE É DE DESENVOLVIMENTO

if (app.Environment.IsDevelopment()) //localhost = Ambiente de Desenvolvimento
{
    //public o documento em /swagger/v1/swagger.json
    app.UseSwagger();

    // /swagger, lendo o documento acima.

    app.UseSwaggerUI(); // Interface
} 

//NOVO : QUANDO ALGUEM PEDIR ICursoRepository, a API entrega uma instancia de CursoRepository
//pate 2 --- O CAMINHO DE ADA REQUISICAO(PIPELINE) =====
app.UseHttpsRedirection(); //REDIRECIONA O USUARIO DE HTTP PARA HTTPS

app.UseAuthentication();
app.UseAuthorization(); // VERIFICO AS PERMISSOES DE ACESSO ( VAMOS UTILIZAR PARA QUANDO TIVERMOS LOGIN)

app.MapControllers(); // API/CURSO - LIGA AS ROTAS DEFINIDAS NAS CONTROLLERS

//app.MapGet("/api/cursos", (EscolaContext db) => db.Curso.ToList()); 

app.Run(); // LIGA A API E DEIXA ELA ESPERANDO AS REQUISICOES
