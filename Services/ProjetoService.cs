using ExoApi.Data;
using ExoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Services
{
    public class ProjetoService
    {
        private readonly AppDbContext _context;

        public ProjetoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Projeto>> Listar()
        {
            return await _context.Projetos.ToListAsync();
        }

        public async Task<Projeto?> BuscarPorId(int id)
        {
            return await _context.Projetos.FindAsync(id);
        }

        public async Task<Projeto> Criar(Projeto projeto)
        {
            _context.Projetos.Add(projeto);

            await _context.SaveChangesAsync();

            return projeto;
        }

        public async Task<bool> Atualizar(int id, Projeto projetoAtualizado)
        {
            var projeto = await BuscarPorId(id);

            if (projeto == null)
            {
                return false;
            }

            projeto.Nome = projetoAtualizado.Nome;
            projeto.Descricao = projetoAtualizado.Descricao;
            projeto.Status = projetoAtualizado.Status;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> Excluir(int id)
        {
            var projeto = await BuscarPorId(id);

            if (projeto == null)
            {
                return false;
            }

            _context.Projetos.Remove(projeto);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}