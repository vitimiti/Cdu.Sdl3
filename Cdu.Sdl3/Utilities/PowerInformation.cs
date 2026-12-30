using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Utilities;

/// <summary>
/// Represents the power information of the system, including remaining time, remaining battery percentage, and power state.
/// </summary>
/// <param name="RemainingTime">The remaining time of the battery.</param>
/// <param name="RemainingPercentage">The remaining battery percentage.</param>
/// <param name="State">The current power state of the system.</param>
public readonly record struct PowerInformation(
    TimeSpan RemainingTime,
    float RemainingPercentage,
    PowerState State
)
{
    /// <summary>
    /// Retrieves the current power information of the system.
    /// </summary>
    /// <param name="error">An error message if the retrieval fails, otherwise <see langword="null"/>.</param>
    /// <returns>A <see cref="PowerInformation"/> instance containing the current power information.</returns>
    public static PowerInformation Retrieve(out string? error)
    {
        error = null;
        var state = Sdl.GetPowerInfo(out var seconds, out var percent);
        if (state is PowerState.Error)
        {
            error = Sdl.GetError();
        }

        return new PowerInformation(
            seconds >= 0 ? TimeSpan.FromSeconds(seconds) : TimeSpan.Zero,
            percent >= 0 ? percent / 100F : 0F,
            state
        );
    }
}
