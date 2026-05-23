using CPTM_app_backend.Entities;
using CPTM_app_backend.Repository;
using CPTM_app_backend.Results;

namespace CPTM_app_backend.Services
{
    public class Services_
    {

        private readonly List<Usuario> _usuarios = new List<Usuario>();
        private int _nextId = 1;
        private readonly UsuarioRepository _usuarioRepository;

        public Services_(UsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
            // Adiciona alguns usuários de exemplo            
        }

        // Método para autenticação (login)
        public Usuario Login(string email, string senha)
        {
            var usuario = _usuarioRepository.GetUsuarioByEmail(email);

            if (usuario == null || usuario.Senha != senha)
            {
                return null; // Retorna null se o usuário não for encontrado ou a senha estiver incorreta
            }

            return usuario;
        }

        public async Task<Formulario> EnviarFormulario(Formulario formulario)
        {
            // Aqui você pode implementar a lógica para processar o formulário, como salvar no banco de dados
            // Por enquanto, vamos apenas retornar o formulário recebido como resposta

            
            var form = await _usuarioRepository.SalvarFormulario(formulario);

            return form;
        }

        public List<Formulario> GetFormulariosByUsuarioId()
        {
          
        }

        public List<Usuario> GetAllUsuarios()
        {
            var list = _usuarioRepository.GetAllUsuarios();

            //valida se a lista é nula ou vazia
            if (list == null || list.Count == 0)
            {
                return new List<Usuario>(); // Retorna uma lista vazia se não houver usuários
            }

            return list;
        }

        public Usuario GetUsuarioById(int id)
        {
            return _usuarios.FirstOrDefault(u => u.Id == id);
        }

        public void AddUsuario(Usuario usuario)
        {
            usuario.Id = _nextId++;
            _usuarios.Add(usuario);
        }

        public bool UpdateUsuario(int id, Usuario usuario)
        {
            var existingUsuario = GetUsuarioById(id);
            if (existingUsuario == null)
            {
                return false;
            }

            existingUsuario.Nome = usuario.Nome;
            existingUsuario.Email = usuario.Email;
            return true;
        }

        public bool DeleteUsuario(int id)
        {
            var usuario = GetUsuarioById(id);
            if (usuario == null)
            {
                return false;
            }

            _usuarios.Remove(usuario);
            return true;
        }
    }
}
