using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Data.Entity;
using ToDoList.Models;
using System.Data.Entity.Migrations;

namespace ToDoList.Repositories
{
    public class Repository<T> where T : class
    {
        protected readonly DbContext Context;

        public Repository()
        {
            Context = new ToDoListEntities();
        }
        public void Add(T Entity)
        {
            Context.Set<T>().Add(Entity);
            complete();
        }

        public void AddRange(IEnumerable<T> Entities)
        {
            Context.Set<T>().AddRange(Entities);
            complete();
        }

        public IEnumerable<T> Find(Expression<Func<T, bool>> predicate)
        {
            return Context.Set<T>().Where(predicate);
        }

        public IEnumerable<T> GetAll()
        {
            return Context.Set<T>().ToList();
        }

        public T GetById(int id)
        {
            return Context.Set<T>().Find(id);
        }

        public void Remove(T Entity)
        {
            Context.Set<T>().Remove(Entity);
            complete();
        }

        public void RemoveRange(IEnumerable<T> Entities)
        {
            Context.Set<T>().RemoveRange(Entities);
            complete();
        }

        public void Update(T entity)
        {
            Context.Set<T>().AddOrUpdate(entity);
            complete();
        }

        public void complete()
        {
            Context.SaveChanges();
        }
    }
}