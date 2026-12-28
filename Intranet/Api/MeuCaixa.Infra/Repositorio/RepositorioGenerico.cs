using MeuCaixa.Core.Interface;
using MeuCaixa.Infra.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Linq.Expressions;

namespace MeuCaixa.Infra.Repositorio;

public class RepositorioGenerico<T> : IRepositorioGenerico<T> where T : class
{
    protected readonly MeuCaixaContexto _contexto;

    public RepositorioGenerico(MeuCaixaContexto contexto)
    {
        _contexto = contexto;
    }

    public ChangeTracker GetChangeTracker() => _contexto.ChangeTracker;

    public T Adicionar(T entidade)
    {
        _contexto.Add(entidade);
        return entidade;
    }

    public void Editar(T entidade)
    {
        _contexto.Attach(entidade);
        _contexto.Entry(entidade).State = EntityState.Modified;
    }

    public EntityState GetState(T entidade) => _contexto.Entry(entidade).State;

    public void Deletar(T entidade)
    {
        _contexto.Set<T>().Remove(entidade);
    }

    public void Carregar(T entidade, Expression<Func<T, object>> exp)
    {
        _contexto.Entry(entidade).Reference(exp).Load();
    }

    public Task CarregarAsync(T entidade, Expression<Func<T, object>> exp)
    {
        return _contexto.Entry(entidade).Reference(exp).LoadAsync();
    }

    public async Task<bool> SalvarAsync()
    {
        return await _contexto.SaveChangesAsync() > 0;
    }

    public IQueryable<T> IQueryable()
    {
        return _contexto.Set<T>();
    }

    public async Task<T[]> SelecionarTodos()
    {
        return await _contexto.Set<T>().ToArrayAsync();
    }
}
