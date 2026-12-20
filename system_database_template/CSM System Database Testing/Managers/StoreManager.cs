using CSM_Database_Testing.Managers;

using System_Database_Template.Entities;

using System_Database_Template_Testing.Utils;

namespace System_Database_Template_Testing.Managers;

/// <summary>
///     Represents a test data storing handler for <see cref="System_Database_Template.SystemDatabase"/> entities.
/// </summary>
public class StoreManager {

    readonly TestingStoreManager _storeManager;

    /// <summary>
    ///     Creates a new instance
    /// </summary>
    /// <param name="storeManager">
    ///     Testing data store manager.
    /// </param>
    public StoreManager(TestingStoreManager storeManager) {
        _storeManager = storeManager;
    }

    /// <summary>
    /// Create and store a new <see cref="EntityState"/> entity in the database.
    /// </summary>
    /// <param name="ref"></param>
    /// <returns></returns>
    public async Task<EntityState> StoreEntityState(EntityState? @ref = null) {
        EntityState entityState = DraftUtils.EntityState(@ref);
        return await _storeManager.Store(entityState);
    }
}
