
using BssYazilim.OnMuhasebe.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace BssYazilim.OnMuhasebe.Commons
{
    public class EfCoreCommonRepository<TEntity> : EfCoreRepository<OnMuhasebeDbContext, TEntity, Guid>,
         ICommonRepository<TEntity> where TEntity : class, IEntity<Guid>
    {
        public EfCoreCommonRepository(IDbContextProvider<OnMuhasebeDbContext> dbContextProvider) 
            : base(dbContextProvider)
        {
        }
        public async Task<TEntity> GetAsync(object id, Expression<Func<TEntity, bool>> predicate = null, params Expression<Func<TEntity, object>>[] includeProperties)
        {
            var queryabla = await WithDetailsAsync(includeProperties);
            TEntity entity;
            if(predicate != null)
            {
                entity = await queryabla.FirstOrDefaultAsync(predicate);
                if (entity == null)
                    throw new EntityNotFoundException(typeof(TEntity),id);
                return entity;
            }
            entity = await queryabla.FirstOrDefaultAsync();
            if (entity == null)
                throw new EntityNotFoundException(typeof(TEntity), id);
            return entity;

        }


        public async Task<TEntity> GetAsync(Expression<Func<TEntity, bool>> predicate = null, params Expression<Func<TEntity, object>>[] includeProperties)
        {
            var querabla = await WithDetailsAsync(includeProperties);
            if (predicate != null)
                return await querabla.FirstOrDefaultAsync(predicate);

            return await querabla.FirstOrDefaultAsync();
        }


        public async Task<TEntity> GetAsync(object id, Expression<Func<TEntity, bool>> predicate = null)
        {
            var querabla = await WithDetailsAsync();
            TEntity entity;
            if(predicate !=null)
            {
                entity = await querabla.FirstOrDefaultAsync(predicate);
                if (entity == null)
                    throw new EntityNotFoundException(typeof(TEntity), id);
                return entity;
            }
            entity = await querabla.FirstOrDefaultAsync();
            if (entity == null)
                throw new EntityNotFoundException(typeof(TEntity), id);
            return entity;
        }

        public async Task<List<TEntity>> GetPagedListAsync<TKey>(int skipCount, int maxResultCount, Expression<Func<TEntity, bool>> predicate = null, Expression<Func<TEntity, TKey>> orderBy = null, params Expression<Func<TEntity, object>>[] includeProperties)
        {
            var queryable = await WithDetailsAsync(includeProperties);
            if (predicate != null)
                queryable = queryable.Where(predicate);

            if (orderBy != null)
                queryable = queryable.OrderBy(orderBy);
            return await queryable.Skip(skipCount).Take(maxResultCount).ToListAsync();
        }
        public async Task<List<TEntity>> GetPagedListAsync<TKey>(int skipCount, int maxResultCount, Expression<Func<TEntity, bool>> predicate = null, Expression<Func<TEntity, TKey>> orderBy = null)
        {
            var querayable = await WithDetailsAsync();
            if (predicate != null)
                querayable = querayable.Where(predicate);
            if (orderBy != null)
                querayable = querayable.OrderBy(orderBy);
            return await querayable
                .Skip(skipCount)
                .Take(maxResultCount)
                .ToListAsync();
        }


        public async Task<List<TEntity>> GetPageLastAsync<TKey>(int skipCount, int maxResultCount, Expression<Func<TEntity, bool>> predicate = null, Expression<Func<TEntity, TKey>> orderBy = null, params Expression<Func<TEntity, object>>[] includeProperties)
        {
            var querayable = await WithDetailsAsync();
            if (predicate != null)
                querayable = querayable.Where(predicate);
            if (orderBy != null)
                querayable = querayable.OrderByDescending(orderBy);
            return await querayable
                .Skip(skipCount)
                .Take(maxResultCount)
                .ToListAsync();
        }
        public async Task<string> GetCodeAsync(Expression<Func<TEntity, string>> propertySelecto, Expression<Func<TEntity, bool>> predicate = null)
        {
            static string CreateNewCode(string code)
            {
                var number = "";
                foreach(var character in code)
                {
                    if (char.IsDigit(character))
                        number += character;
                    else
                        number = "";
                }
                var newNumber = number == "" ? "1" : (long.Parse(number) + 1).ToString();
                var difference = code.Length - newNumber.Length;
                if (difference < 0)
                    difference = 0;

                var newCode = code.Substring(0, difference);
                newCode += newNumber;
                return newCode;
            }


            var dbSet = await GetDbSetAsync();
            var maxCode = predicate == null ? await dbSet.MaxAsync(propertySelecto) : await dbSet.Where(predicate).MaxAsync(propertySelecto);
            return maxCode == null ? "0000000000000001" : CreateNewCode(maxCode);
        }
        public async Task<IList<TEntity>> FromSqlRawAsync(string sql, params object[] parameters)
        {
            var context = await GetDbContextAsync();
            return await context.Set<TEntity>().FromSqlRaw(sql, parameters).ToListAsync();

        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate = null)
        {
            var dbSet = await GetDbSetAsync();
            return predicate == null ? await dbSet.AnyAsync() : await dbSet.AnyAsync(predicate);

        }

       

   



    




     
    }
}
