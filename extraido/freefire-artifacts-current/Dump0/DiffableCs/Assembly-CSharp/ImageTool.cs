// Dll : Assembly-CSharp.dll
// Namespace: 
public class ImageTool // TypeDefIndex: 410
{

	// Fields
	private static readonly byte[] PVR_ID; // 0x0
	private static readonly byte[] MAGIC_UGC_HEADER; // 0x8
	private static readonly int MAGIC_UGC_HEADER_Size; // 0x10

	// Methods

	// RVA: 0x3525D48 Offset: 0x3525D48 VA: 0x3525D48
	private static void TryGetTextureParam(byte[] data, out ImageTool.TextureParam param, out int mipmapCount, out bool isReadable) { }

	// RVA: 0x352635C Offset: 0x352635C VA: 0x352635C
	public static Texture2D Reload(Texture2D tex, byte[] data, bool forceReadable, string debugName) { }

	// RVA: 0x3526A54 Offset: 0x3526A54 VA: 0x3526A54
	public static Texture2D Load(byte[] data, bool forceReadable = false, string debugName) { }

	// RVA: 0x35272C4 Offset: 0x35272C4 VA: 0x35272C4
	private static int AlignUp(int value, int alignment) { }

	// RVA: 0x3526914 Offset: 0x3526914 VA: 0x3526914
	private static bool IsTextureSizeCompatible(TextureFormat format, int width, int height, out int compatibleWidth, out int compatibleHeight) { }

	// RVA: 0x35272D8 Offset: 0x35272D8 VA: 0x35272D8
	private static bool LoadRawTextureData(Texture2D texture2D, byte[] data, ImageTool.TextureParam param, string debugName) { }

	// RVA: 0x3527770 Offset: 0x3527770 VA: 0x3527770
	private static bool TryCopyPixels(Texture2D source, Texture2D target, int width, int height) { }

	// RVA: 0x3526BFC Offset: 0x3526BFC VA: 0x3526BFC
	private static Texture2D LoadTextureWithFallback(byte[] data, ImageTool.TextureParam param, bool isMipmap, bool isReadable, string debugName) { }

	// RVA: 0x3527BDC Offset: 0x3527BDC VA: 0x3527BDC
	public void .ctor() { }

	// RVA: 0x3527BE4 Offset: 0x3527BE4 VA: 0x3527BE4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct TextureParam // TypeDefIndex: 409
{

	// Fields
	public TextureFormat format; // 0x0
	public int width; // 0x4
	public int height; // 0x8
	public int offset; // 0xC
	public int length; // 0x10
}
