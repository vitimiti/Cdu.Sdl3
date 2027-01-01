namespace Cdu.Sdl3.Gpu;

/// <summary>
/// Represents the format of a vertex element in a GPU vertex buffer.
/// </summary>
public enum GpuVertexElementFormat
{
    /// <summary>
    /// An invalid vertex element format.
    /// </summary>
    Invalid,

    /// <summary>
    /// A single-component signed integer vertex element.
    /// </summary>
    Int,

    /// <summary>
    /// A two-component signed integer vertex element.
    /// </summary>
    Int2,

    /// <summary>
    /// A three-component signed integer vertex element.
    /// </summary>
    Int3,

    /// <summary>
    /// A four-component signed integer vertex element.
    /// </summary>
    Int4,

    /// <summary>
    /// A single-component unsigned integer vertex element.
    /// </summary>
    UInt,

    /// <summary>
    /// A two-component unsigned integer vertex element.
    /// </summary>
    UInt2,

    /// <summary>
    /// A three-component unsigned integer vertex element.
    /// </summary>
    UInt3,

    /// <summary>
    /// A four-component unsigned integer vertex element.
    /// </summary>
    UInt4,

    /// <summary>
    /// A single-component floating-point vertex element.
    /// </summary>
    Float,

    /// <summary>
    /// A two-component floating-point vertex element.
    /// </summary>
    Float2,

    /// <summary>
    /// A three-component floating-point vertex element.
    /// </summary>
    Float3,

    /// <summary>
    /// A four-component floating-point vertex element.
    /// </summary>
    Float4,

    /// <summary>
    /// A two-component byte vertex element.
    /// </summary>
    Byte2,

    /// <summary>
    /// A four-component byte vertex element.
    /// </summary>
    Byte4,

    /// <summary>
    /// A two-component unsigned byte vertex element.
    /// </summary>
    UByte2,

    /// <summary>
    /// A four-component unsigned byte vertex element.
    /// </summary>
    UByte4,

    /// <summary>
    /// A two-component normalized byte vertex element.
    /// </summary>
    Byte2Norm,

    /// <summary>
    /// A four-component normalized byte vertex element.
    /// </summary>
    Byte4Norm,

    /// <summary>
    /// A two-component normalized unsigned byte vertex element.
    /// </summary>
    UByte2Norm,

    /// <summary>
    /// A four-component normalized unsigned byte vertex element.
    /// </summary>
    UByte4Norm,

    /// <summary>
    /// A two-component short vertex element.
    /// </summary>
    Short2,

    /// <summary>
    /// A four-component short vertex element.
    /// </summary>
    Short4,

    /// <summary>
    /// A two-component unsigned short vertex element.
    /// </summary>
    UShort2,

    /// <summary>
    /// A four-component unsigned short vertex element.
    /// </summary>
    UShort4,

    /// <summary>
    /// A two-component normalized short vertex element.
    /// </summary>
    Short2Norm,

    /// <summary>
    /// A four-component normalized short vertex element.
    /// </summary>
    Short4Norm,

    /// <summary>
    /// A two-component normalized unsigned short vertex element.
    /// </summary>
    UShort2Norm,

    /// <summary>
    /// A four-component normalized unsigned short vertex element.
    /// </summary>
    UShort4Norm,

    /// <summary>
    /// A two-component half-precision floating-point vertex element.
    /// </summary>
    Half2,

    /// <summary>
    /// A four-component half-precision floating-point vertex element.
    /// </summary>
    Half4,
}
