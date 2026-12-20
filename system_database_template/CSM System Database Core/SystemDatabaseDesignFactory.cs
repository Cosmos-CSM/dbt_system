using CSM_Foundation_Core.Core.Utils;

using Microsoft.EntityFrameworkCore.Design;

namespace System_Database_Template;

/// <summary>
///     EF Design time factory for <see cref="SystemDatabase"/>
/// </summary>
internal class SystemDatabaseDesignFactory
    : IDesignTimeDbContextFactory<SystemDatabase> {


    public SystemDatabase CreateDbContext(string[] args) {
        ConsoleUtils.Warning(
            "Designing database using a design factory",
            new Dictionary<string, object?> {
                { "DesignFactory", GetType().FullName },
                { "Database", typeof(SystemDatabase).FullName  },
            }
        );

        return new SystemDatabase();
    }
   
}
