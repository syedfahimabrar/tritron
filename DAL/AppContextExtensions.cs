using DAL;
using DAL.NotifierEntities;
using System;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Linq;

public static class DbContextExtensions
{
    public static ObjectContext UnderlyingContext(this DbContext context)
    {
        return ((IObjectContextAdapter)context).ObjectContext;
    }

    public static NotifierEntity GetNotifierEntity<TEntity>
        (this AppContext dbContext, IQueryable iQueryable) where TEntity : class
    {
        ObjectQuery objectQuery = dbContext.GetObjectQuery<TEntity>(iQueryable);
        return new NotifierEntity()
        {
            SqlQuery = objectQuery.ToTraceString(),
            SqlConnectionString = objectQuery.SqlConnectionString(),
            SqlParameters = objectQuery.SqlParameters()
        };
    }

    public static ObjectQuery GetObjectQuery<TEntity>
        (this DbContext dbContext, IQueryable query) where TEntity : class
    {
        if (query is ObjectQuery)
        {
            return query as ObjectQuery;
        }

        if (dbContext == null)
        {
            throw new ArgumentException("dbContext cannot be null");
        }

        ObjectSet<TEntity> objectSet = dbContext.UnderlyingContext().CreateObjectSet<TEntity>();
        IQueryProvider iQueryProvider = ((IQueryable)objectSet).Provider;

        // Use the provider and expression to create the ObjectQuery.
        return (ObjectQuery)iQueryProvider.CreateQuery(query.Expression);
    }

}