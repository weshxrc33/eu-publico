// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Graphics/Texture.h")]
[NativeHeader("Runtime/Streaming/TextureStreamingManager.h")]
[UsedByNativeCode]
public class Texture : Object // TypeDefIndex: 42343
{

	// Fields
	public static readonly int GenerateAllMips; // 0x0

	// Properties
	public int mipmapCount { get; }
	public static int customMasterTextureLimit { set; }
	public virtual int width { get; set; }
	public virtual int height { get; set; }
	public virtual TextureDimension dimension { get; set; }
	public virtual bool isReadable { get; }
	public TextureWrapMode wrapMode { get; set; }
	public FilterMode filterMode { get; set; }
	public int anisoLevel { get; set; }
	public float mipMapBias { set; }

	// Methods

	// RVA: 0x8D786D8 Offset: 0x8D786D8 VA: 0x8D786D8
	protected void .ctor() { }

	[NativeName("GetMipmapCount")]
	// RVA: 0x8D78760 Offset: 0x8D78760 VA: 0x8D78760
	public int get_mipmapCount() { }

	[NativeName("SetGlobalAnisoLimits")]
	// RVA: 0x8D787B0 Offset: 0x8D787B0 VA: 0x8D787B0
	public static void SetGlobalAnisotropicFilteringLimits(int forcedMin, int globalMax) { }

	// RVA: 0x8D78814 Offset: 0x8D78814 VA: 0x8D78814
	public static void set_customMasterTextureLimit(int value) { }

	// RVA: 0x8D78864 Offset: 0x8D78864 VA: 0x8D78864
	private int GetDataWidth() { }

	// RVA: 0x8D788B4 Offset: 0x8D788B4 VA: 0x8D788B4
	private int GetDataHeight() { }

	// RVA: 0x8D78904 Offset: 0x8D78904 VA: 0x8D78904
	private TextureDimension GetDimension() { }

	// RVA: 0x8D78954 Offset: 0x8D78954 VA: 0x8D78954 Slot: 4
	public virtual int get_width() { }

	// RVA: 0x8D789A4 Offset: 0x8D789A4 VA: 0x8D789A4 Slot: 5
	public virtual void set_width(int value) { }

	// RVA: 0x8D789E4 Offset: 0x8D789E4 VA: 0x8D789E4 Slot: 6
	public virtual int get_height() { }

	// RVA: 0x8D78A34 Offset: 0x8D78A34 VA: 0x8D78A34 Slot: 7
	public virtual void set_height(int value) { }

	// RVA: 0x8D78A74 Offset: 0x8D78A74 VA: 0x8D78A74 Slot: 8
	public virtual TextureDimension get_dimension() { }

	// RVA: 0x8D78AC4 Offset: 0x8D78AC4 VA: 0x8D78AC4 Slot: 9
	public virtual void set_dimension(TextureDimension value) { }

	// RVA: 0x8D78B04 Offset: 0x8D78B04 VA: 0x8D78B04 Slot: 10
	public virtual bool get_isReadable() { }

	[NativeName("GetWrapModeU")]
	// RVA: 0x8D78B54 Offset: 0x8D78B54 VA: 0x8D78B54
	public TextureWrapMode get_wrapMode() { }

	// RVA: 0x8D78BA4 Offset: 0x8D78BA4 VA: 0x8D78BA4
	public void set_wrapMode(TextureWrapMode value) { }

	// RVA: 0x8D78C08 Offset: 0x8D78C08 VA: 0x8D78C08
	public FilterMode get_filterMode() { }

	// RVA: 0x8D78C58 Offset: 0x8D78C58 VA: 0x8D78C58
	public void set_filterMode(FilterMode value) { }

	// RVA: 0x8D78CBC Offset: 0x8D78CBC VA: 0x8D78CBC
	public int get_anisoLevel() { }

	// RVA: 0x8D78D0C Offset: 0x8D78D0C VA: 0x8D78D0C
	public void set_anisoLevel(int value) { }

	// RVA: 0x8D78D70 Offset: 0x8D78D70 VA: 0x8D78D70
	public void set_mipMapBias(float value) { }

	// RVA: 0x8D78DD4 Offset: 0x8D78DD4 VA: 0x8D78DD4
	internal ulong GetPixelDataSize(int mipLevel, int element = 0) { }

	// RVA: 0x8D78E40 Offset: 0x8D78E40 VA: 0x8D78E40
	internal ulong GetPixelDataOffset(int mipLevel, int element = 0) { }

	// RVA: 0x8D78EAC Offset: 0x8D78EAC VA: 0x8D78EAC
	internal TextureColorSpace GetTextureColorSpace(bool linear) { }

	// RVA: 0x8D78EB4 Offset: 0x8D78EB4 VA: 0x8D78EB4
	internal TextureColorSpace GetTextureColorSpace(GraphicsFormat format) { }

	// RVA: 0x8D78F1C Offset: 0x8D78F1C VA: 0x8D78F1C
	internal bool ValidateFormat(TextureFormat format) { }

	// RVA: 0x8D79120 Offset: 0x8D79120 VA: 0x8D79120
	internal bool ValidateFormat(GraphicsFormat format, FormatUsage usage) { }

	// RVA: 0x8D79300 Offset: 0x8D79300 VA: 0x8D79300
	internal UnityException CreateNonReadableException(Texture t) { }

	// RVA: 0x8D793A4 Offset: 0x8D793A4 VA: 0x8D793A4
	internal UnityException CreateNativeArrayLengthOverflowException() { }

	// RVA: 0x8D7941C Offset: 0x8D7941C VA: 0x8D7941C
	private static void .cctor() { }
}
