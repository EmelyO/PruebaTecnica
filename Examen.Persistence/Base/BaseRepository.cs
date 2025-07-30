using Examen.Domain.Base;
using Examen.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Examen.Application.Interfaces.Repositories;

namespace Examen.Persistence.Base
{
    public abstract class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class
    {
        public readonly ExamenContext _context;
        public readonly DbSet<TEntity> _dbSet;
        public BaseRepository(ExamenContext context)
        {
            _context = context;
            _dbSet = _context.Set<TEntity>();

        }
        public virtual async Task<OperationResult<List<TEntity>>> GetAllAsync(Expression<Func<TEntity, bool>> filter)
        {
            try
            {

                var data = await _dbSet.Where(filter).ToListAsync();
                return OperationResult<List<TEntity>>.Success($"Entidad {typeof(TEntity)} retrieved successfully", data);
            }
            catch (Exception ex)
            {
                return OperationResult<List<TEntity>>.Failure($"Error obteniendo entidades: {typeof(TEntity)} - {ex.Message}");
            }
        }
        public virtual async Task<OperationResult<TEntity>> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _dbSet.FindAsync(id);
                if (entity is null)
                {
                    return OperationResult<TEntity>.Failure("La entidad no se encuentra en la base de datos");
                }
                return OperationResult<TEntity>.Success($"Entidad {typeof(TEntity)} encontrada correctamente", entity);
            }
            catch (Exception)
            {
                return OperationResult<TEntity>.Failure($"Error obteniendo entidades: {typeof(TEntity)}");

            }
        }
        public virtual async Task<OperationResult<TEntity>> AddAsync(TEntity entity)
        {
            try
            {
                await _dbSet.AddAsync(entity);
                await _context.SaveChangesAsync();
                return OperationResult<TEntity>.Success($"Entidad {typeof(TEntity)} añadido correctamente", entity);
            }
            catch (Exception ex)
            {

                return OperationResult<TEntity>.Failure($"Error añadiendo entidad {typeof(TEntity)} - {ex.Message}");
            }
        }
        public virtual async Task<OperationResult<TEntity>> UpdateAsync(TEntity entity)
        {
            try
            {
                _context.Entry(entity).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return OperationResult<TEntity>.Success($"Entidad {typeof(TEntity)} actualizado correctamente", entity);
            }
            catch (Exception ex)
            {
                return OperationResult<TEntity>.Failure($"Error actulizando entidad: {typeof(TEntity)} - {ex.Message}");
            }
        }
        public virtual async Task<OperationResult<TEntity>> DeleteAsync(TEntity entity)
        {
            try
            {
                _dbSet.Remove(entity);
                await _context.SaveChangesAsync();
                return OperationResult<TEntity>.Success($"Entidad {typeof(TEntity)} actualizado correctamente", entity);
            }
            catch (Exception ex)
            {
                return OperationResult<TEntity>.Failure($"Error actulizando entidad: {typeof(TEntity)} - {ex.Message}");
            }
        }
        public virtual async Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> filter)
        {

            return await _dbSet.AnyAsync(filter);

        }
    }
}
