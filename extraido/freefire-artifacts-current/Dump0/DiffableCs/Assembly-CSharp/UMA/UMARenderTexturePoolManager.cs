// Dll : Assembly-CSharp.dll
// Namespace: UMA
public class UMARenderTexturePoolManager // TypeDefIndex: 1162
{

	// Fields
	private static UMARenderTexturePoolManager _instance; // 0x0
	public static int MAX_CACHE; // 0x8
	public static int freeCount; // 0xC
	private Dictionary<int, UMARenderTexturePool> mPools; // 0x10

	// Properties
	public static UMARenderTexturePoolManager instance { get; }

	// Methods

	// RVA: 0x1ACBB88 Offset: 0x1ACBB88 VA: 0x1ACBB88
	public static UMARenderTexturePoolManager get_instance() { }

	// RVA: 0x1ACBCD0 Offset: 0x1ACBCD0 VA: 0x1ACBCD0
	private void .ctor() { }

	// RVA: 0x1ACBD5C Offset: 0x1ACBD5C VA: 0x1ACBD5C
	public RenderTexture GetRenderTexture(int width, int height, RenderTextureFormat textFormat, bool enableMipmap) { }

	// RVA: 0x1ACC18C Offset: 0x1ACC18C VA: 0x1ACC18C
	public void RecycleRenderTexture(RenderTexture rt) { }

	// RVA: 0x1ACC640 Offset: 0x1ACC640 VA: 0x1ACC640
	public void Clear() { }

	// RVA: 0x1ACBDA4 Offset: 0x1ACBDA4 VA: 0x1ACBDA4
	private UMARenderTexturePool GetPool(RenderTextureFormat textFormat) { }

	// RVA: 0x1ACCCDC Offset: 0x1ACCCDC VA: 0x1ACCCDC
	public bool UseRenderTextureGetTemporary() { }

	// RVA: 0x1ACCD60 Offset: 0x1ACCD60 VA: 0x1ACCD60
	private static void .cctor() { }
}
