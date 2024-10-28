using System;
using System.Data;
using System.Data.Common;
using JetBrains.Annotations;

namespace ReactiveUIDemo.Common.Database
{
    public class DbConnectionFactory : IDbConnectionFactory
    {
        [NotNull] private readonly Func<IsolationLevel, DbConnection> _factory;

        public DbConnectionFactory([NotNull] Func<IsolationLevel, DbConnection> factory)
        {
            _factory = factory;
        }

        [NotNull]
        public DbConnection CreateDbConnection(IsolationLevel isolationLevel = IsolationLevel.Unspecified)
            => _factory(isolationLevel)!;

        #region Implementation of IDbConnectionFactory

        public IDbConnection CreateConnection(IsolationLevel isolationLevel = IsolationLevel.Unspecified) => CreateDbConnection(isolationLevel);
        
        #endregion Implementation of IDbConnectionFactory
    }
}