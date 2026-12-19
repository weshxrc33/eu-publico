// Dll : Assembly-CSharp.dll
// Namespace: UMA
internal class UMARenderTexturePool // TypeDefIndex: 1163
{

	// Fields
	private Dictionary<int, List<RenderTexture>> mTexturePool; // 0x10
	private RenderTextureDescriptor mTextureDescriptor; // 0x18
	private RenderTextureFormat mTextureFormat; // 0x4C

	// Methods

	// RVA: 0x1ACCBEC Offset: 0x1ACCBEC VA: 0x1ACCBEC
	public void .ctor(RenderTextureFormat textureFMT) { }

	// RVA: 0x1ACC258 Offset: 0x1ACC258 VA: 0x1ACC258
	public void RecylceRenderTexture(RenderTexture rt) { }

	// RVA: 0x1ACBE9C Offset: 0x1ACBE9C VA: 0x1ACBE9C
	public RenderTexture GetRenderTexture(int width, int height, bool enableMipmap) { }

	// RVA: 0x1ACC7BC Offset: 0x1ACC7BC VA: 0x1ACC7BC
	public void Clean() { }

	// RVA: 0x1ACCDC8 Offset: 0x1ACCDC8 VA: 0x1ACCDC8
	private int GetHashKey(int width, int height, bool enableMipmap) { }

	// RVA: 0x1ACC4DC Offset: 0x1ACC4DC VA: 0x1ACC4DC
	public static void RelaseSingle(RenderTexture rt) { }

	// RVA: 0x1ACCE60 Offset: 0x1ACCE60 VA: 0x1ACCE60
	public static bool UseRenderTextureGetTemporary() { }
}
