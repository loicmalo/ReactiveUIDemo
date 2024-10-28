using System.Data;
using JetBrains.Annotations;

namespace ReactiveUIDemo.Common.Database
{
    public interface IDbConnectionFactory
    {
        [NotNull] IDbConnection CreateConnection(IsolationLevel isolationLevel = IsolationLevel.Unspecified);
    }
}