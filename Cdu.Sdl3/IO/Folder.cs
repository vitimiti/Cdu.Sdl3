namespace Cdu.Sdl3.IO;

/// <summary>
/// Identifies a standard user folder that can be retrieved through SDL.
/// </summary>
/// <remarks>
/// Folder availability depends on the platform and the user's environment:
/// <list type="bullet">
///   <item>
///     <description>Windows supports all listed folders except <see cref="PublicShare"/>. <see cref="Downloads"/>, <see cref="SavedGames"/>, and <see cref="Screenshots"/> require Windows Vista or later.</description>
///   </item>
///   <item>
///     <description>Linux (XDG) supports <see cref="Home"/>, <see cref="Desktop"/>, <see cref="Documents"/>, <see cref="Downloads"/>, <see cref="Music"/>, <see cref="Pictures"/>, <see cref="PublicShare"/>, <see cref="Templates"/>, and <see cref="Videos"/>.</description>
///   </item>
///   <item>
///     <description>macOS supports <see cref="Home"/>, <see cref="Desktop"/>, <see cref="Documents"/>, <see cref="Downloads"/>, <see cref="Music"/>, <see cref="Pictures"/>, <see cref="PublicShare"/>, <see cref="Templates"/>, and <see cref="Videos"/>. The <see cref="Videos"/> folder is named Movies.</description>
///   </item>
/// </list>
/// </remarks>
public enum Folder
{
    /// <summary>
    /// The folder containing the current user's data, preferences, and documents.
    /// </summary>
    Home,

    /// <summary>
    /// The folder containing files displayed on the desktop.
    /// </summary>
    Desktop,

    /// <summary>
    /// The folder for user documents, such as projects.
    /// </summary>
    Documents,

    /// <summary>
    /// The folder for files downloaded from the internet.
    /// </summary>
    Downloads,

    /// <summary>
    /// The folder for music files.
    /// </summary>
    Music,

    /// <summary>
    /// The folder for picture and image files.
    /// </summary>
    Pictures,

    /// <summary>
    /// The folder for files intended to be shared with other users on the computer.
    /// </summary>
    PublicShare,

    /// <summary>
    /// The folder for game save files. Available on Windows Vista and later.
    /// </summary>
    SavedGames,

    /// <summary>
    /// The folder for application screenshots. Available on Windows Vista and later.
    /// </summary>
    Screenshots,

    /// <summary>
    /// The folder for templates used when creating new files.
    /// </summary>
    Templates,

    /// <summary>
    /// The folder for video files; named Movies on macOS.
    /// </summary>
    Videos,
}
