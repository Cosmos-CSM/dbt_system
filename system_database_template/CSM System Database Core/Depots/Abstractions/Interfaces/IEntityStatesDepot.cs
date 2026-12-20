using CSM_Database_Core.Depots.Abstractions.Interfaces;

using System_Database_Template.Entities;

namespace System_Database_Template.Depots.Abstractions.Interfaces;

/// <summary>
///     Represents an entities depot provider for <see cref="EntityState"/>.
/// </summary>
public interface IEntityStatesDepot
    : IDepot<EntityState>
{
}
