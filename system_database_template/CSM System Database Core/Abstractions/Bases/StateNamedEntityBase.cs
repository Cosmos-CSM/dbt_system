using CSM_Database_Core.Entities.Abstractions.Bases;

using System_Database_Template.Abstractions.Interfaces;

namespace System_Database_Template.Abstractions.Bases;

/// <summary>
/// Represents a state entity base class that extends NamedEntityBase and adds a State property.
/// </summary>
public abstract class StateNamedEntityBase
 : NamedEntityBase, IStateReference
{
    /// <inheritdoc/>
    public long State { get; set; }
}
