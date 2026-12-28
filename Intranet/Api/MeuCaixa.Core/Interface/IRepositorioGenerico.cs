using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Linq.Expressions;

namespace MeuCaixa.Core.Interface;

public interface IConsultaGenerica<T> where T : class
{
    IQueryable<T> IQueryable();
}

public interface IRepositorioGenerico<T> : IConsultaGenerica<T> where T : class
{
    T Adicionar(T entidade);
    void Editar(T entidade);
    void Deletar(T entidade);
    Task<bool> SalvarAsync();
    Task<T[]> SelecionarTodos();
    ChangeTracker GetChangeTracker();
    void Carregar(T entidade, Expression<Func<T, object>> exp);
    Task CarregarAsync(T entidade, Expression<Func<T, object>> exp);
    EntityState GetState(T entidade);
}
