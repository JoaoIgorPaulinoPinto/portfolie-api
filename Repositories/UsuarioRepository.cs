using portfolie.Models;

namespace portfolie.Repositories
{
    public class UsuarioRepository
    {
        private static List<Usuario> produtos = new();

        public List<Usuario> GetAll() => produtos;

        public Produto GetById(int id) =>
            produtos.FirstOrDefault(p => p.Id == id);

        public void Add(Usuario produto)
        {
            produto.Id = produtos.Count + 1;
            produtos.Add(produto);
        }

        public void Update(Usuario produto)
        {
            var p = GetById(produto.Id);
            if (p == null) return;

            p.Nome = produto.Nome;
            p.Preco = produto.Preco;
        }

        public void Delete(int id)
        {
            var p = GetById(id);
            if (p != null) produtos.Remove(p);
        }
    }
}
