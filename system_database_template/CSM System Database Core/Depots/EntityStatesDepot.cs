using CSM_Database_Core.Depots.Abstractions.Bases;
using CSM_Database_Core.Entities.Abstractions.Interfaces;

using CSM_Foundation_Core.Abstractions.Interfaces;

using System_Database_Template.Depots.Abstractions.Interfaces;
using System_Database_Template.Entities;

namespace System_Database_Template.Depots;

/// <inheritdoc cref="IEntityStatesDepot"/>
public class EntityStatesDepot
    : DepotBase<SystemDatabase, EntityState>, IEntityStatesDepot {

    /// <summary>
    ///     Creates a new instance.
    /// </summary>
    /// <param name="Database">
    ///     System database context dependency.
    /// </param>
    /// <param name="Disposer">
    ///     Data disposition context manager.
    /// </param>
    public EntityStatesDepot(SystemDatabase Database, IDisposer<IEntity>? Disposer)
        : base(Database, Disposer) {
    }
}
