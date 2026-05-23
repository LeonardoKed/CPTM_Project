using CPTM_app_backend.Entities;
using CPTM_app_backend.Results;
using CPTM_app_backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CPTM_app_backend.Controllers
{
    [Route("api/usuariocontroller")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly Services_ _services;
        private readonly string _key;

        public UsuarioController(Services_ services, IConfiguration configuration)
        {
            _services = services;
            _key = configuration["JwtSettings:SecretKey"];

            Console.WriteLine("Hello World - Entrei Agora");
        }



        [HttpPost("login")]        
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            if (string.IsNullOrWhiteSpace(loginRequest.Email) || string.IsNullOrWhiteSpace(loginRequest.Senha))
            {
                return BadRequest(new LoginResults
                {
                    Sucesso = false,
                    Mensagem = "E-mail e senha são obrigatórios." 
                });
            }

            var usuario = _services.Login(loginRequest.Email, loginRequest.Senha);
                       
            if (usuario != null)
            {
                // Gerar o token JWT
                var tokenHandler = new JwtSecurityTokenHandler();                
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.Name, usuario.Nome),
                        new Claim(ClaimTypes.Email, usuario.Email),
                        new Claim("usuario_id", usuario.Id.ToString()),// Adiciona o ID do usuário como claim
                        new Claim(ClaimTypes.Role, usuario.Perfil) // Exemplo de claim de função, se necessário
                    }),

                    Expires = DateTime.UtcNow.AddHours(1), // Token válido por 1 hora
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key)), SecurityAlgorithms.HmacSha256Signature)
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);
                var tokenString = tokenHandler.WriteToken(token);

                return Ok(new LoginResults
                {
                    Sucesso = true,
                    Mensagem = $"Seja bem-vindo, {usuario.Nome}.",
                    Token = tokenString 
                });
            }

            return Unauthorized(new LoginResults
            {
                Sucesso = false,
                Mensagem = "Credenciais inválidas."
            });
        }

        [HttpPost("enviarForm")]
        [Authorize]
        public async Task<IActionResult> EnviarForm([FromForm] Formulario formulario)
         {
            if (formulario == null)
            {
                return BadRequest("O formulário não pode ser nulo.");
            }            

            // Recupera o UsuarioId do token JWT
            var usuarioIdClaim = User.Claims.FirstOrDefault(c => c.Type == "usuario_id");
            if (usuarioIdClaim == null)
            {
                return Unauthorized("Usuário não autenticado.");
            }

            formulario.usuario_id = int.Parse(usuarioIdClaim.Value); // Certifique-se que o campo existe no Formulario

            await _services.EnviarFormulario(formulario);


            return Ok(new LoginResults
            {
                Sucesso = true,
                Mensagem = "Formulario enviado com sucesso",
                
            });
        }

        [Authorize]
        [HttpGet("formularios")]
        public async Task<IActionResult> GetFormularios()
        {
            // Recupera o UsuarioId do token JWT
            var usuarioIdClaim = User.Claims.FirstOrDefault(c => c.Type == "usuario_id");
            if (usuarioIdClaim == null)
            {
                return Unauthorized("Usuário não autenticado.");
            }
            int usuarioId = int.Parse(usuarioIdClaim.Value);
            // Aqui você pode implementar a lógica para recuperar os formulários associados ao usuário
            // Por exemplo, você pode chamar um método no serviço para obter os formulários do banco de dados
            var formularios = await _services.GetFormulariosByUsuarioId(usuarioId);

            return Ok(formularios);
        }


        // GET: api/usuarios
        [HttpGet]
        [Route("getallusuarios")]
        [Authorize(Roles = "admin")]
        public IActionResult GetUsuarios()
        {
            return Ok(_services.GetAllUsuarios());
        }


        // GET: api/usuarios/{id}
        [HttpGet("{id}")]
        public IActionResult GetUsuario(int id)
        {
            var usuario = _services.GetUsuarioById(id);
            if (usuario == null)
            {
                return NotFound("Usuário não encontrado.");
            }

            return Ok(usuario);
        }


        // POST: api/usuarios
        [HttpPost]
        public IActionResult PostUsuario([FromBody] string nomeUsuario)
        {
            if (string.IsNullOrWhiteSpace(nomeUsuario))
            {
                return BadRequest("O nome do usuário não pode ser vazio.");
            }

            _services.AddUsuario(new Usuario { Nome = nomeUsuario });
            return CreatedAtAction(nameof(GetUsuario), new { id = _services.GetAllUsuarios().Count - 1 }, nomeUsuario);
        }

        // PUT: api/usuarios/{id}
        [HttpPut("{id}")]
        public IActionResult PutUsuario(int id, [FromBody] string nomeUsuario)
        {
            var usuario = _services.GetUsuarioById(id);
            {
                return NotFound("Usuário não encontrado.");
            }

            if (string.IsNullOrWhiteSpace(nomeUsuario))
            {
                return BadRequest("O nome do usuário não pode ser vazio.");
            }

            usuario.Nome = nomeUsuario;
            return NoContent();
        }


        // DELETE: api/usuarios/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteUsuario(int id)
        {
            var usuario = _services.GetUsuarioById(id);
            if (usuario == null)
            {
                return NotFound("Usuário não encontrado.");
            }

            _services.DeleteUsuario(id);
            return NoContent();
        }

        [HttpPost("cadastrarUsuario")]
        [Authorize(Roles = "admin")]
        public IActionResult CadastrarUsuario([FromBody] Usuario novoUsuario)
        {
            _services.AddUsuario(novoUsuario);
            return Ok("Usuário cadastrado com sucesso.");
        }



    }
}
