using CPTM_app_backend.Entities;
using MySql.Data.MySqlClient;
using System.Globalization;

namespace CPTM_app_backend.Repository
{
    public class UsuarioRepository
    {
        //private readonly List<Usuario> _usuarios = new List<Usuario>();
        private readonly string _connectionString;

        public UsuarioRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            // Inicialização do repositório, se necessário
        }

        public Usuario GetUsuarioByEmail(string email)
        {
            Usuario usuario = null;

            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                using (var command = new MySqlCommand("SELECT Id, Nome, Email, Senha, Perfil FROM usuario WHERE Email = @Email", connection))
                {
                    command.Parameters.AddWithValue("@Email", email);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            usuario = new Usuario
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Nome = reader["Nome"].ToString(),
                                Email = reader["Email"].ToString(),
                                Senha = reader["Senha"].ToString(),
                                Perfil = reader["Perfil"].ToString()
                            };
                        }
                    }
                }
            }

            return usuario;
        }

        public async Task<Formulario> SalvarFormulario(Formulario formulario)
        {

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    using (var command = new MySqlCommand("INSERT INTO formulario (nomeContratada, numeroContrato, localEscopo, representante,siglaArea,areaGestora,supervisoraAmbiental,QuantidadeEfluente,latitude,longitude, usuario_id) VALUES (@NomeContratada, @NumeroContrato, @LocalEscopo, @Representante,@SiglaArea,@AreaGestora,@SupervisoraAmbiental, @QuantidadeEfluente,@Latitude,@Longitude,@UsuarioId)", connection))
                    {
                        command.Parameters.AddWithValue("@NomeContratada", formulario.nomeContratada);
                        command.Parameters.AddWithValue("@NumeroContrato", formulario.numeroContrato);
                        command.Parameters.AddWithValue("@LocalEscopo", formulario.localEscopo);
                        command.Parameters.AddWithValue("@Representante", formulario.representante);

                        command.Parameters.AddWithValue("@SiglaArea", formulario.siglaArea);
                        command.Parameters.AddWithValue("@AreaGestora", formulario.areaGestora);
                        command.Parameters.AddWithValue("@SupervisoraAmbiental", formulario.supervisoraAmbiental);

                        command.Parameters.AddWithValue("@QuantidadeEfluente", formulario.QuantidadeEfluente);

                        command.Parameters.AddWithValue("@Latitude", formulario.latitude);
                        command.Parameters.AddWithValue("@Longitude", formulario.longitude);

                        command.Parameters.AddWithValue("@UsuarioId", formulario.usuario_id);

                        await command.ExecuteNonQueryAsync();

                        Console.WriteLine("Consulta SQL executada com sucesso.");
                    }
                }
            }

            catch (MySqlException ex)
            {
                Console.WriteLine($"Erro ao executar consulta SQL: {ex.Message}");
                throw; // Re-lança a exceção para análise adicional
            }

            return formulario;
        }

        public List<Usuario> GetAllUsuarios()
        {
            var usuarios = new List<Usuario>();
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new MySqlCommand("SELECT Id, Nome, Email FROM usuario", connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            usuarios.Add(new Usuario
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Nome = reader["Nome"].ToString(),
                                Email = reader["Email"].ToString()
                            });
                        }
                    }
                }
            }
            return usuarios;
        }

        public Usuario cadastrarUsuario(Usuario usuario)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                using (var command = new MySqlCommand("INSERT INTO usuario (UsuarioNomeApp, Nome, Sobrenome, Email, Senha, Ativo, Perfil) VALUES (@UsuarioNomeApp, @Nome, @Sobrenome, @Email, @Senha, @Ativo, @Perfil)", connection))
                {
                    command.Parameters.AddWithValue("@UsuarioNomeApp", usuario.UsuarioNomeApp);
                    command.Parameters.AddWithValue("@Nome", usuario.Nome);
                    command.Parameters.AddWithValue("@Sobrenome", usuario.Sobrenome);
                    command.Parameters.AddWithValue("@Email", usuario.Email);
                    command.Parameters.AddWithValue("@Senha", usuario.Senha);
                    command.Parameters.AddWithValue("@Ativo", usuario.Ativo);
                    command.Parameters.AddWithValue("@Perfil", usuario.Perfil);

                    command.ExecuteNonQuery();
                }
            }
            return usuario;
        }

        public Usuario GetUsuarioById(int id)
        {
            Usuario usuario = null;
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new MySqlCommand("SELECT Id, Nome, Email FROM usuario WHERE Id = @Id", connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            usuario = new Usuario
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Nome = reader["Nome"].ToString(),
                                Email = reader["Email"].ToString()
                            };
                        }
                    }
                }
            }
            return usuario;
        }
    }
}
