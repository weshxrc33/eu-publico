// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Experimental.Rendering
[NativeHeader("Runtime/Graphics/Format.h")]
[NativeHeader("Runtime/Graphics/GraphicsFormatUtility.bindings.h")]
[NativeHeader("Runtime/Graphics/TextureFormat.h")]
public class GraphicsFormatUtility // TypeDefIndex: 42845
{

	// Fields
	private static readonly GraphicsFormat[] tableNoStencil; // 0x0
	private static readonly GraphicsFormat[] tableStencil; // 0x8

	// Methods

	[FreeFunction("GetGraphicsFormat_Native_Texture")]
	// RVA: 0x8DB9B88 Offset: 0x8DB9B88 VA: 0x8DB9B88
	internal static GraphicsFormat GetFormat(Texture texture) { }

	// RVA: 0x8DB9D84 Offset: 0x8DB9D84 VA: 0x8DB9D84
	public static GraphicsFormat GetGraphicsFormat(TextureFormat format, bool isSRGB) { }

	[FreeFunction(IsThreadSafe = true)]
	// RVA: 0x8DCDFEC Offset: 0x8DCDFEC VA: 0x8DCDFEC
	private static GraphicsFormat GetGraphicsFormat_Native_TextureFormat(TextureFormat format, bool isSRGB) { }

	// RVA: 0x8DCE050 Offset: 0x8DCE050 VA: 0x8DCE050
	public static GraphicsFormat GetGraphicsFormat(RenderTextureFormat format, bool isSRGB) { }

	[FreeFunction(IsThreadSafe = false)]
	// RVA: 0x8DCE108 Offset: 0x8DCE108 VA: 0x8DCE108
	private static GraphicsFormat GetGraphicsFormat_Native_RenderTextureFormat(RenderTextureFormat format, bool isSRGB) { }

	// RVA: 0x8DBBDA0 Offset: 0x8DBBDA0 VA: 0x8DBBDA0
	public static GraphicsFormat GetGraphicsFormat(RenderTextureFormat format, RenderTextureReadWrite readWrite) { }

	[FreeFunction(IsThreadSafe = true)]
	// RVA: 0x8DCE16C Offset: 0x8DCE16C VA: 0x8DCE16C
	private static GraphicsFormat GetDepthStencilFormatFromBitsLegacy_Native(int minimumDepthBits) { }

	// RVA: 0x8DCE1BC Offset: 0x8DCE1BC VA: 0x8DCE1BC
	internal static GraphicsFormat GetDepthStencilFormat(int minimumDepthBits) { }

	[FreeFunction(IsThreadSafe = true)]
	// RVA: 0x8DCE268 Offset: 0x8DCE268 VA: 0x8DCE268
	public static int GetDepthBits(GraphicsFormat format) { }

	// RVA: 0x8DCE2B8 Offset: 0x8DCE2B8 VA: 0x8DCE2B8
	public static GraphicsFormat GetDepthStencilFormat(int minimumDepthBits, int minimumStencilBits) { }

	[FreeFunction(IsThreadSafe = true)]
	// RVA: 0x8DCE4E8 Offset: 0x8DCE4E8 VA: 0x8DCE4E8
	public static bool IsSRGBFormat(GraphicsFormat format) { }

	[FreeFunction(IsThreadSafe = true)]
	// RVA: 0x8DCE538 Offset: 0x8DCE538 VA: 0x8DCE538
	public static GraphicsFormat GetSRGBFormat(GraphicsFormat format) { }

	[FreeFunction(IsThreadSafe = true)]
	// RVA: 0x8DCE588 Offset: 0x8DCE588 VA: 0x8DCE588
	public static GraphicsFormat GetLinearFormat(GraphicsFormat format) { }

	[FreeFunction(IsThreadSafe = true)]
	// RVA: 0x8DCE5D8 Offset: 0x8DCE5D8 VA: 0x8DCE5D8
	public static RenderTextureFormat GetRenderTextureFormat(GraphicsFormat format) { }

	[FreeFunction(IsThreadSafe = true)]
	// RVA: 0x8DCE628 Offset: 0x8DCE628 VA: 0x8DCE628
	private static bool IsCompressedFormat_Native_TextureFormat(TextureFormat format) { }

	// RVA: 0x8DCE678 Offset: 0x8DCE678 VA: 0x8DCE678
	public static bool IsCompressedFormat(TextureFormat format) { }

	[FreeFunction(IsThreadSafe = true)]
	// RVA: 0x8DCE724 Offset: 0x8DCE724 VA: 0x8DCE724
	private static bool CanDecompressFormat(GraphicsFormat format, bool wholeImage) { }

	// RVA: 0x8DCE788 Offset: 0x8DCE788 VA: 0x8DCE788
	internal static bool CanDecompressFormat(GraphicsFormat format) { }

	[FreeFunction(IsThreadSafe = true)]
	// RVA: 0x8DCE83C Offset: 0x8DCE83C VA: 0x8DCE83C
	public static bool IsDepthStencilFormat(GraphicsFormat format) { }

	[FreeFunction(IsThreadSafe = true)]
	// RVA: 0x8DCE88C Offset: 0x8DCE88C VA: 0x8DCE88C
	public static bool IsPVRTCFormat(GraphicsFormat format) { }

	[FreeFunction("IsCompressedCrunchTextureFormat", IsThreadSafe = true)]
	// RVA: 0x8DCE8DC Offset: 0x8DCE8DC VA: 0x8DCE8DC
	public static bool IsCrunchFormat(TextureFormat format) { }

	// RVA: 0x8DCE92C Offset: 0x8DCE92C VA: 0x8DCE92C
	private static void .cctor() { }
}
