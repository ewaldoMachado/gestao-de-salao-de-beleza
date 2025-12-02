using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Api.Dominio.DTOs;
using Api.Dominio.Entidades;
using Api.Dominio.Enuns;
using Api.Dominio.ModelViews;
using Api.Dominio.Servicos;
using Api.Infraestrutura.Db;
using Api.Dominio;
using Api.Dominio.Interfaces;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
        key = Configuration?.GetSection("Jwt")?.ToString() ?? "";
    }

    private string key = "";
    public IConfiguration Configuration { get; set; } = default!;

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddAuthentication(option =>
        {
            option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(option =>
        {
            option.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateLifetime = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                ValidateIssuer = false,
                ValidateAudience = false,
            };
        });

        services.AddAuthorization();

        services.AddScoped<IFuncionarioServico, FuncionarioServico>();
        services.AddScoped<IProdutoServico, ProdutoServico>();

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Insira o token JWT aqui"
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme{
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    new string[] {}
                }
            });
        });

        services.AddDbContext<DbContexto>(options =>
        {
            options.UseMySql(
                Configuration.GetConnectionString("MySql"),
                ServerVersion.AutoDetect(Configuration.GetConnectionString("MySql"))
            );
        });

        services.AddCors(options =>
        {
            options.AddDefaultPolicy(
                builder =>
                {
                    builder.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                });
        });
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseCors();

        app.UseEndpoints(endpoints =>
        {

            #region Home
            endpoints.MapGet("/", () => Results.Json(new Home())).AllowAnonymous().WithTags("Home");
            #endregion

            string GerarTokenJwt(Funcionario funcionario)
            {
                if (string.IsNullOrEmpty(key)) return string.Empty;

                var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
                var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

                var claims = new List<Claim>()
                {
                    new Claim("Email", funcionario.Email),
                    new Claim("Perfil", funcionario.Perfil),
                    new Claim(ClaimTypes.Role, funcionario.Perfil),
                };

                var token = new JwtSecurityToken(
                    claims: claims,
                    expires: DateTime.Now.AddDays(1),
                    signingCredentials: credentials
                );

                return new JwtSecurityTokenHandler().WriteToken(token);
            }

            #region Funcionarios
            endpoints.MapPost("/funcionarios/login", ([FromBody] LoginDTO loginDTO, IFuncionarioServico funcionarioServico) =>
            {
                var funcionario = funcionarioServico.Login(loginDTO);
                if (funcionario != null)
                {
                    string token = GerarTokenJwt(funcionario);
                    return Results.Ok(new FuncionarioLogado
                    {
                        Email = funcionario.Email,
                        Perfil = funcionario.Perfil,
                        Token = token
                    });
                }
                else
                    return Results.Unauthorized();
            }).AllowAnonymous().WithTags("Funcionarios");

            endpoints.MapGet("/Funcionarios", ([FromQuery] int? pagina, IFuncionarioServico funcionarioServico) =>
            {
                var funcionario = new List<FuncionarioModelView>();
                var funcionarios = funcionarioServico.Todos(pagina);
                foreach (var item in funcionarios)
                {
                    funcionario.Add(new FuncionarioModelView
                    {
                        Id = item.Id,
                        Nome = item.Nome,
                        Email = item.Email,
                        Perfil = item.Perfil
                    });
                }
                return Results.Ok(funcionario);
            })
            .RequireAuthorization()
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Admin" })
            .WithTags("Funcionarios");

            endpoints.MapGet("/Funcionarios/{id}", ([FromRoute] int id, IFuncionarioServico funcionarioServico) =>
            {
                var funcionario = funcionarioServico.BuscaPorId(id);
                if (funcionario == null) return Results.NotFound();
                return Results.Ok(new FuncionarioModelView
                {
                    Id = funcionario.Id,
                    Nome = funcionario.Nome,
                    Email = funcionario.Email,
                    Perfil = funcionario.Perfil
                });
            })
            .RequireAuthorization()
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Admin" })
            .WithTags("Funcionarios");

            endpoints.MapPost("/funcionarios", ([FromBody] FuncionarioDTO funcionarioDTO, IFuncionarioServico funcionarioServico) =>
            {
                var validacao = new ErrosDeValidacao
                {
                    Mensagens = new List<string>()
                };

                if (string.IsNullOrEmpty(funcionarioDTO.Nome))
                    validacao.Mensagens.Add("Nome não pode ser vazio");
                if (string.IsNullOrEmpty(funcionarioDTO.Email))
                    validacao.Mensagens.Add("Email não pode ser vazio");
                if (string.IsNullOrEmpty(funcionarioDTO.Senha))
                    validacao.Mensagens.Add("Senha não pode ser vazia");
                if (funcionarioDTO.Perfil == null)
                    validacao.Mensagens.Add("Perfil não pode ser vazio");

                if (validacao.Mensagens.Count > 0)
                    return Results.BadRequest(validacao);

                var funcionario = new Funcionario
                {
                    Nome = funcionarioDTO.Nome,
                    Email = funcionarioDTO.Email,
                    Senha = funcionarioDTO.Senha,
                    Perfil = funcionarioDTO?.Perfil?.ToString() ?? Perfil.Colaborador.ToString()
                };

                funcionarioServico.Incluir(funcionario);

                return Results.Created($"/funcionario/{funcionario.Id}", new FuncionarioModelView
                {
                    Id = funcionario.Id,
                    Nome = funcionario.Nome,
                    Email = funcionario.Email,
                    Perfil = funcionario.Perfil
                });
            })
            .RequireAuthorization()
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Admin" })
            .WithTags("Funcionarios");
            #endregion

            #region Produtos
            ErrosDeValidacao validaDTO(ProdutoDTO produtoDTO)
            {
                var validacao = new ErrosDeValidacao
                {
                    Mensagens = new List<string>()
                };

                if (string.IsNullOrEmpty(produtoDTO.Nome))
                    validacao.Mensagens.Add("O campo nome não pode ser vazio");

                if (string.IsNullOrEmpty(produtoDTO.Marca))
                    validacao.Mensagens.Add("O campo Marca não pode ser vazio");

                if (string.IsNullOrEmpty(produtoDTO.Descricao))
                    validacao.Mensagens.Add("O campo Descrição não pode ser vazio");

                if (produtoDTO?.Preco == null)
                    validacao.Mensagens.Add("O campo Descrição não pode ser vazio");

                return validacao;
            }

            endpoints.MapPost("/produtos", ([FromBody] ProdutoDTO produtoDTO, IProdutoServico produtoServico) =>
            {
                var validacao = validaDTO(produtoDTO);
                if (validacao.Mensagens.Count > 0)
                    return Results.BadRequest(validacao);

                var produto = new Produto
                {
                    Nome = produtoDTO.Nome,
                    Marca = produtoDTO.Marca,
                    Descricao = produtoDTO.Descricao,
                    Preco = produtoDTO.Preco
                };
                produtoServico.Incluir(produto);

                return Results.Created($"/produto/{produto.Id}", produto);
            })
            .RequireAuthorization()
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Admin, Colaborador" })
            .WithTags("Produtos");

            endpoints.MapGet("/produtos", ([FromQuery] int? pagina, IProdutoServico produtoServico) =>
            {
                var produtos = produtoServico.Todos(pagina)
                    .ToList()
                    .Select(p => new ProdutoModelView
                    {
                        Id = p.Id,
                        Nome = p.Nome,
                        Marca = p.Marca,
                        Descricao = p.Descricao,
                        Preco = p.Preco.ToString("F2")
                    });

                return Results.Ok(produtos);
            }).RequireAuthorization().WithTags("Produtos");

            endpoints.MapGet("/produtos/{id}", ([FromRoute] int id, IProdutoServico produtoServico) =>
            {
                var produto = produtoServico.BuscaPorId(id);
                if (produto == null) return Results.NotFound();
                var vm = new ProdutoModelView
                {
                    Id = produto.Id,
                    Nome = produto.Nome,
                    Marca = produto.Marca,
                    Descricao = produto.Descricao,
                    Preco = produto.Preco.ToString("F2")
                };
                return Results.Ok(vm);
            })
            .RequireAuthorization()
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Admin, Colaborador" })
            .WithTags("produtos");

            endpoints.MapPut("/produtos/{id}", ([FromRoute] int id, ProdutoDTO produtoDTO, IProdutoServico produtoServico) =>
            {
                var produto = produtoServico.BuscaPorId(id);
                if (produto == null) return Results.NotFound();

                var validacao = validaDTO(produtoDTO);
                if (validacao.Mensagens.Count > 0)
                    return Results.BadRequest(validacao);

                produto.Nome = produtoDTO.Nome;
                produto.Marca = produtoDTO.Marca;
                produto.Descricao = produtoDTO.Descricao;
                produto.Preco = produtoDTO.Preco;

                produtoServico.Atualizar(produto);

                return Results.Ok(produto);
            })
            .RequireAuthorization()
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Admin" })
            .WithTags("Produtos");

            endpoints.MapDelete("/produtos/{id}", ([FromRoute] int id, IProdutoServico produtoServico) =>
            {
                var produto = produtoServico.BuscaPorId(id);
                if (produto == null) return Results.NotFound();

                produtoServico.Apagar(produto);

                return Results.NoContent();
            })
            .RequireAuthorization()
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Admin" })
            .WithTags("Produtos");
            #endregion
        });
    }
}