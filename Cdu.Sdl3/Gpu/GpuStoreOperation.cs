namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the possible store operations for a GPU resource.
/// </summary>
public enum GpuStoreOperation
{
    /// <summary>
    /// Store the contents of the resource.
    /// </summary>
    Store,

    /// <summary>
    /// The contents of the resource are not needed.
    /// </summary>
    DontCare,

    /// <summary>
    /// Resolve the contents of the resource.
    /// </summary>
    Resolve,

    /// <summary>
    /// Resolve and store the contents of the resource.
    /// </summary>
    ResolveAndStore,
}
