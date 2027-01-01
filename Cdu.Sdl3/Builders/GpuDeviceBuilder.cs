using Cdu.Sdl3.Gpu;
using Cdu.Sdl3.Internals;
using Cdu.Sdl3.Properties;

namespace Cdu.Sdl3.Builders;

/// <summary>
/// Builder class for creating and configuring GPU devices.
/// </summary>
public sealed class GpuDeviceBuilder
{
    private readonly List<Exception> _exceptions = [];

    private PropertyGroup? _props;

    /// <summary>
    /// Sets the debug mode for the GPU device.
    /// </summary>
    /// <param name="debugMode">Indicates whether to enable debug mode.</param>
    /// <returns>The current instance of <see cref="GpuDeviceBuilder"/>.</returns>
    public GpuDeviceBuilder WithDebugMode(bool debugMode)
    {
        try
        {
            InitProps();
            _props!.SetProperty(Sdl.PropGpuDeviceCreateDebugModeBoolean, debugMode);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets the preference for low power mode for the GPU device.
    /// </summary>
    /// <param name="preferLowPower">Indicates whether to prefer low power mode.</param>
    /// <returns>The current instance of <see cref="GpuDeviceBuilder"/>.</returns>
    public GpuDeviceBuilder PreferLowPower(bool preferLowPower)
    {
        try
        {
            InitProps();
            _props!.SetProperty(Sdl.PropGpuDeviceCreatePreferLowPowerBoolean, preferLowPower);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets the verbosity mode for the GPU device.
    /// </summary>
    /// <param name="verbose">Indicates whether to enable verbose mode.</param>
    /// <returns>The current instance of <see cref="GpuDeviceBuilder"/>.</returns>
    public GpuDeviceBuilder AsVerbose(bool verbose)
    {
        try
        {
            InitProps();
            _props!.SetProperty(Sdl.PropGpuDeviceCreateVerboseBoolean, verbose);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets the name for the GPU device.
    /// </summary>
    /// <param name="name">The name of the GPU device.</param>
    /// <returns>The current instance of <see cref="GpuDeviceBuilder"/>.</returns>
    public GpuDeviceBuilder WithName(string? name)
    {
        try
        {
            InitProps();
            _props!.SetProperty(Sdl.PropGpuDeviceCreateNameString, name);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Enables or disables the clip distance feature for the GPU device.
    /// </summary>
    /// <param name="clipDistance">Indicates whether to enable the clip distance feature.</param>
    /// <returns>The current instance of <see cref="GpuDeviceBuilder"/>.</returns>
    public GpuDeviceBuilder WithClipDistanceFeature(bool clipDistance)
    {
        try
        {
            InitProps();
            _props!.SetProperty(Sdl.PropGpuDeviceCreateFeatureClipDistanceBoolean, clipDistance);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Enables or disables the depth clamping feature for the GPU device.
    /// </summary>
    /// <param name="depthClamping">Indicates whether to enable the depth clamping feature.</param>
    /// <returns>The current instance of <see cref="GpuDeviceBuilder"/>.</returns>
    public GpuDeviceBuilder WithDepthClampingFeature(bool depthClamping)
    {
        try
        {
            InitProps();
            _props!.SetProperty(Sdl.PropGpuDeviceCreateFeatureDepthClampingBoolean, depthClamping);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Enables or disables the indirect draw first instance feature for the GPU device.
    /// </summary>
    /// <param name="indirectDrawFirstInstance">Indicates whether to enable the indirect draw first instance feature.</param>
    /// <returns>The current instance of <see cref="GpuDeviceBuilder"/>.</returns>
    public GpuDeviceBuilder WithIndirectDrawFirstInstanceFeature(bool indirectDrawFirstInstance)
    {
        try
        {
            InitProps();
            _props!.SetProperty(
                Sdl.PropGpuDeviceCreateFeatureIndirectDrawFirstInstanceBoolean,
                indirectDrawFirstInstance
            );
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Enables or disables the anisotropy feature for the GPU device.
    /// </summary>
    /// <param name="anisotropy">Indicates whether to enable the anisotropy feature.</param>
    /// <returns>The current instance of <see cref="GpuDeviceBuilder"/>.</returns>
    public GpuDeviceBuilder WithAnisotropyFeature(bool anisotropy)
    {
        try
        {
            InitProps();
            _props!.SetProperty(Sdl.PropGpuDeviceCreateFeatureAnisotropyBoolean, anisotropy);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Enables or disables the use of private shaders for the GPU device.
    /// </summary>
    /// <param name="privateShaders">Indicates whether to enable private shaders.</param>
    /// <returns>The current instance of <see cref="GpuDeviceBuilder"/>.</returns>
    public GpuDeviceBuilder WithPrivateShaders(bool privateShaders)
    {
        try
        {
            InitProps();
            _props!.SetProperty(Sdl.PropGpuDeviceCreateShadersPrivateBoolean, privateShaders);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Enables or disables the use of SPIR-V shaders for the GPU device.
    /// </summary>
    /// <param name="spirVShaders">Indicates whether to enable SPIR-V shaders.</param>
    /// <returns>The current instance of <see cref="GpuDeviceBuilder"/>.</returns>
    public GpuDeviceBuilder WithSpirVShaders(bool spirVShaders)
    {
        try
        {
            InitProps();
            _props!.SetProperty(Sdl.PropGpuDeviceCreateShadersSpirVBoolean, spirVShaders);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Enables or disables the use of DXBC shaders for the GPU device.
    /// </summary>
    /// <param name="dxbcShaders">Indicates whether to enable DXBC shaders.</param>
    /// <returns>The current instance of <see cref="GpuDeviceBuilder"/>.</returns>
    public GpuDeviceBuilder WithDxbcShaders(bool dxbcShaders)
    {
        try
        {
            InitProps();
            _props!.SetProperty(Sdl.PropGpuDeviceCreateShadersDxbcBoolean, dxbcShaders);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Enables or disables the use of DXIL shaders for the GPU device.
    /// </summary>
    /// <param name="dxilShaders">Indicates whether to enable DXIL shaders.</param>
    /// <returns>The current instance of <see cref="GpuDeviceBuilder"/>.</returns>
    public GpuDeviceBuilder WithDxilShaders(bool dxilShaders)
    {
        try
        {
            InitProps();
            _props!.SetProperty(Sdl.PropGpuDeviceCreateShadersDxilBoolean, dxilShaders);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Enables or disables the use of MSL shaders for the GPU device.
    /// </summary>
    /// <param name="mslShaders">Indicates whether to enable MSL shaders.</param>
    /// <returns>The current instance of <see cref="GpuDeviceBuilder"/>.</returns>
    public GpuDeviceBuilder WithMslShaders(bool mslShaders)
    {
        try
        {
            InitProps();
            _props!.SetProperty(Sdl.PropGpuDeviceCreateShadersMslBoolean, mslShaders);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Enables or disables the use of Metal library shaders for the GPU device.
    /// </summary>
    /// <param name="metalLibShaders">Indicates whether to enable Metal library shaders.</param>
    /// <returns>The current instance of <see cref="GpuDeviceBuilder"/>.</returns>
    public GpuDeviceBuilder WithMetalLibShaders(bool metalLibShaders)
    {
        try
        {
            InitProps();
            _props!.SetProperty(Sdl.PropGpuDeviceCreateShadersMetalLibBoolean, metalLibShaders);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Allows or disallows fewer resource slots for D3D12.
    /// </summary>
    /// <param name="allow">Indicates whether to allow fewer resource slots for D3D12.</param>
    /// <returns>The current instance of <see cref="GpuDeviceBuilder"/>.</returns>
    public GpuDeviceBuilder AllowFewerResourceSlotsForD3D12(bool allow)
    {
        try
        {
            InitProps();
            _props!.SetProperty(Sdl.PropGpuDeviceCreateD3D12AllowFewerResourceSlotsBoolean, allow);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets the semantic name for D3D12.
    /// </summary>
    /// <param name="semanticName">The semantic name to set for D3D12.</param>
    /// <returns>The current instance of <see cref="GpuDeviceBuilder"/>.</returns>
    public GpuDeviceBuilder WithSemanticNameForD3D12(string? semanticName)
    {
        try
        {
            InitProps();
            _props!.SetProperty(Sdl.PropGpuDeviceCreateD3D12SemanticNameString, semanticName);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets the Agility SDK version for D3D12.
    /// </summary>
    /// <param name="version">The Agility SDK version to set for D3D12.</param>
    /// <returns>The current instance of <see cref="GpuDeviceBuilder"/>.</returns>
    public GpuDeviceBuilder WithAgilitySdkVersionFroD3D12(long version)
    {
        try
        {
            InitProps();
            _props!.SetProperty(Sdl.PropGpuDeviceCreateD3D12AgilitySdkVersionNumber, version);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets the Agility SDK path for D3D12.
    /// </summary>
    /// <param name="path">The Agility SDK path to set for D3D12.</param>
    /// <returns>The current instance of <see cref="GpuDeviceBuilder"/>.</returns>
    public GpuDeviceBuilder WithAgilitySdkPathForD3D12(string? path)
    {
        try
        {
            InitProps();
            _props!.SetProperty(Sdl.PropGpuDeviceCreateD3D12AgilitySdkPathString, path);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Requires or does not require hardware acceleration for Vulkan.
    /// </summary>
    /// <param name="require">Indicates whether to require hardware acceleration for Vulkan.</param>
    /// <returns>The current instance of <see cref="GpuDeviceBuilder"/>.</returns>
    public GpuDeviceBuilder RequireHardwareAccelerationForVulkan(bool require)
    {
        try
        {
            InitProps();
            _props!.SetProperty(
                Sdl.PropGpuDeviceCreateVulkanRequireHardwareAccelerationBoolean,
                require
            );
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Sets the Vulkan options for the GPU device.
    /// </summary>
    /// <param name="optionsPointer">A pointer to the Vulkan options.</param>
    /// <returns>The current instance of <see cref="GpuDeviceBuilder"/>.</returns>
    public GpuDeviceBuilder WithVulkanOptions(nint optionsPointer)
    {
        try
        {
            InitProps();
            _props!.SetProperty(Sdl.PropGpuDeviceCreateVulkanOptionsPointer, optionsPointer);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Allows or disallows Mac Family 1 for Metal.
    /// </summary>
    /// <param name="allow">Indicates whether to allow Mac Family 1 for Metal.</param>
    /// <returns>The current instance of <see cref="GpuDeviceBuilder"/>.</returns>
    public GpuDeviceBuilder AllowMacFamily1ForMetal(bool allow)
    {
        try
        {
            InitProps();
            _props!.SetProperty(Sdl.PropGpuDeviceCreateMetalAllowMacFamily1Boolean, allow);
            return this;
        }
        catch (Exception ex)
        {
            _exceptions.Add(ex);
            return this;
        }
    }

    /// <summary>
    /// Builds the GPU device with the specified properties.
    /// </summary>
    /// <returns>The created <see cref="GpuDevice"/> instance.</returns>
    public unsafe GpuDevice Build()
    {
        if (_exceptions.Count > 0)
        {
            throw new AggregateException(_exceptions);
        }

        InitProps();
        var handle = Sdl.CreateGpuDeviceWithProperties(_props!.ID);
        return handle is null
            ? throw new InvalidCastException(
                $"Unable to create GPU device with the provided properties: {Sdl.GetError()}."
            )
            : new GpuDevice(handle);
    }

    /// <summary>
    /// Tries to build the GPU device with the specified properties.
    /// </summary>
    /// <param name="device">The created <see cref="GpuDevice"/> instance if successful; otherwise, <see langword="null"/>.</param>
    /// <param name="error">The error message if the build fails; otherwise, null.</param>
    /// <returns><see langword="true"/> if the GPU device was successfully built; otherwise, <see langword="false"/>.</returns>
    public bool TryBuild(out GpuDevice? device, out string? error)
    {
        try
        {
            device = Build();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            device = null;
            error = ex.Message;
            return false;
        }
    }

    private void InitProps() => _props ??= new PropertyGroup();
}
