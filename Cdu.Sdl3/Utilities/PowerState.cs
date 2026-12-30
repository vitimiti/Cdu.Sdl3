namespace Cdu.Sdl3.Utilities;

/// <summary>
/// Represents the power state of the system.
/// </summary>
public enum PowerState
{
    /// <summary>
    /// An error occurred while retrieving the power state.
    /// </summary>
    Error = -1,

    /// <summary>
    /// The power state is unknown.
    /// </summary>
    Unknown,

    /// <summary>
    /// The system is running on battery power.
    /// </summary>
    OnBattery,

    /// <summary>
    /// The system has no battery.
    /// </summary>
    NoBattery,

    /// <summary>
    /// The system is charging.
    /// </summary>
    Charging,

    /// <summary>
    /// The system is fully charged.
    /// </summary>
    Charged,
}
