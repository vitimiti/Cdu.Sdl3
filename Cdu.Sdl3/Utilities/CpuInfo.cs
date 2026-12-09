using Cdu.Sdl3.Internals;

namespace Cdu.Sdl3.Utilities;

/// <summary>
/// A utility class that provides information about the CPU and system capabilities.
/// </summary>
public static class CpuInfo
{
    /// <summary>
    /// Gets the number of logical CPU cores.
    /// </summary>
    public static int LogicalCpuCoreCount => Sdl.GetNumLogicalCpuCores();

    /// <summary>
    /// Gets the CPU cache line size in bytes.
    /// </summary>
    public static int CpuCacheLineSize => Sdl.GetCpuCacheLineSize();

    /// <summary>
    /// Gets the amount of system RAM in MiB.
    /// </summary>
    public static int SystemRamInMiB => Sdl.GetSystemRam();

    /// <summary>
    /// Gets the system page size in bytes.
    /// </summary>
    public static int SystemPageSizeInBytes => Sdl.GetSystemPageSize();

    /// <summary>
    /// Gets the SIMD alignment in bytes.
    /// </summary>
    public static ulong SimdAlignmentInBytes => Sdl.GetSimdAlignment();

    /// <summary>
    /// Gets a value indicating whether the CPU has AltiVec support.
    /// </summary>
    public static bool HasAltiVec => Sdl.HasAltiVec();

    /// <summary>
    /// Gets a value indicating whether the CPU has MMX support.
    /// </summary>
    public static bool HasMmx => Sdl.HasMmx();

    /// <summary>
    /// Gets a value indicating whether the CPU has SSE support.
    /// </summary>
    public static bool HasSse => Sdl.HasSse();

    /// <summary>
    /// Gets a value indicating whether the CPU has SSE2 support.
    /// </summary>
    public static bool HasSse2 => Sdl.HasSse2();

    /// <summary>
    /// Gets a value indicating whether the CPU has SSE3 support.
    /// </summary>
    public static bool HasSse3 => Sdl.HasSse3();

    /// <summary>
    /// Gets a value indicating whether the CPU has SSE4.1 support.
    /// </summary>
    public static bool HasSse41 => Sdl.HasSse41();

    /// <summary>
    /// Gets a value indicating whether the CPU has SSE4.2 support.
    /// </summary>
    public static bool HasSse42 => Sdl.HasSse42();

    /// <summary>
    /// Gets a value indicating whether the CPU has AVX support.
    /// </summary>
    public static bool HasAvx => Sdl.HasAvx();

    /// <summary>
    /// Gets a value indicating whether the CPU has AVX2 support.
    /// </summary>
    public static bool HasAvx2 => Sdl.HasAvx2();

    /// <summary>
    /// Gets a value indicating whether the CPU has AVX-512F support.
    /// </summary>
    public static bool HasAvx512F => Sdl.HasAvx512F();

    /// <summary>
    /// Gets a value indicating whether the CPU has ARM SIMD support.
    /// </summary>
    public static bool HasArmSimd => Sdl.HasArmSimd();

    /// <summary>
    /// Gets a value indicating whether the CPU has NEON support.
    /// </summary>
    public static bool HasNeon => Sdl.HasNeon();

    /// <summary>
    /// Gets a value indicating whether the CPU has LSX support.
    /// </summary>
    public static bool HasLsx => Sdl.HasLsx();

    /// <summary>
    /// Gets a value indicating whether the CPU has LASX support.
    /// </summary>
    public static bool HasLasx => Sdl.HasLasx();
}
