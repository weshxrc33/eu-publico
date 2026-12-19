// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[UsedByNativeCode]
[NativeHeader("Runtime/Shaders/GraphicsBuffer.h")]
[NativeHeader("Runtime/Export/Graphics/GraphicsBuffer.bindings.h")]
public sealed class GraphicsBuffer // TypeDefIndex: 42287
{

	// Fields
	internal IntPtr m_Ptr; // 0x10
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[Flags]
public enum Target // TypeDefIndex: 42286
{

	// Fields
	public int value__; // 0x0
	public const GraphicsBuffer.Target Vertex = 1;
	public const GraphicsBuffer.Target Index = 2;
	public const GraphicsBuffer.Target CopySource = 4;
	public const GraphicsBuffer.Target CopyDestination = 8;
	public const GraphicsBuffer.Target Structured = 16;
	public const GraphicsBuffer.Target Raw = 32;
	public const GraphicsBuffer.Target Append = 64;
	public const GraphicsBuffer.Target Counter = 128;
	public const GraphicsBuffer.Target IndirectArguments = 256;
	public const GraphicsBuffer.Target Constant = 512;
}
