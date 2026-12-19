// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Graphics/GeneratedTextures.h")]
[HelpURL("texture-type-default")]
[NativeHeader("Runtime/Graphics/Texture2D.h")]
[UsedByNativeCode]
[ExcludeFromPreset]
public sealed class Texture2D : Texture // TypeDefIndex: 42344
{

	// Fields
	internal const int streamingMipmapsPriorityMin = -128;
	internal const int streamingMipmapsPriorityMax = 127;

	// Properties
	public TextureFormat format { get; }
	[StaticAccessor("builtintex")]
	public static Texture2D whiteTexture { get; }
	[StaticAccessor("builtintex")]
	public static Texture2D blackTexture { get; }
	[StaticAccessor("builtintex")]
	public static Texture2D normalTexture { get; }
	public override bool isReadable { get; }

	// Methods

	[NativeName("GetTextureFormat")]
	// RVA: 0x8D7946C Offset: 0x8D7946C VA: 0x8D7946C
	public TextureFormat get_format() { }

	// RVA: 0x8D794BC Offset: 0x8D794BC VA: 0x8D794BC
	public static Texture2D get_whiteTexture() { }

	// RVA: 0x8D794FC Offset: 0x8D794FC VA: 0x8D794FC
	public static Texture2D get_blackTexture() { }

	// RVA: 0x8D7953C Offset: 0x8D7953C VA: 0x8D7953C
	public static Texture2D get_normalTexture() { }

	[FreeFunction("Texture2DScripting::Create")]
	// RVA: 0x8D7957C Offset: 0x8D7957C VA: 0x8D7957C
	private static bool Internal_CreateImpl(Texture2D mono, int w, int h, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, IntPtr nativeTex, string mipmapLimitGroupName) { }

	// RVA: 0x8D79620 Offset: 0x8D79620 VA: 0x8D79620
	private static void Internal_Create(Texture2D mono, int w, int h, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, IntPtr nativeTex, string mipmapLimitGroupName) { }

	// RVA: 0x8D7971C Offset: 0x8D7971C VA: 0x8D7971C Slot: 10
	public override bool get_isReadable() { }

	[NativeName("Apply")]
	// RVA: 0x8D7976C Offset: 0x8D7976C VA: 0x8D7976C
	private void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable) { }

	[NativeName("SetPixel")]
	// RVA: 0x8D797D8 Offset: 0x8D797D8 VA: 0x8D797D8
	private void SetPixelImpl(int image, int mip, int x, int y, Color color) { }

	[NativeName("GetPixel")]
	// RVA: 0x8D79900 Offset: 0x8D79900 VA: 0x8D79900
	private Color GetPixelImpl(int image, int mip, int x, int y) { }

	[NativeName("GetPixelBilinear")]
	// RVA: 0x8D79A2C Offset: 0x8D79A2C VA: 0x8D79A2C
	private Color GetPixelBilinearImpl(int image, int mip, float u, float v) { }

	[FreeFunction(Name = "Texture2DScripting::ReadPixels", HasExplicitThis = true)]
	// RVA: 0x8D79B58 Offset: 0x8D79B58 VA: 0x8D79B58
	private void ReadPixelsImpl(Rect source, int destX, int destY, bool recalculateMipMaps) { }

	[FreeFunction(Name = "Texture2DScripting::SetPixels", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D79C64 Offset: 0x8D79C64 VA: 0x8D79C64
	private void SetPixelsImpl(int x, int y, int w, int h, Color[] pixel, int miplevel, int frame) { }

	[FreeFunction(Name = "Texture2DScripting::LoadRawData", HasExplicitThis = true)]
	// RVA: 0x8D79D00 Offset: 0x8D79D00 VA: 0x8D79D00
	private bool LoadRawTextureDataImpl(IntPtr data, ulong size) { }

	[FreeFunction(Name = "Texture2DScripting::LoadRawData", HasExplicitThis = true)]
	// RVA: 0x8D79D6C Offset: 0x8D79D6C VA: 0x8D79D6C
	private bool LoadRawTextureDataImplArray(byte[] data) { }

	[FreeFunction(Name = "Texture2DScripting::LoadRawDataWithOffset", HasExplicitThis = true)]
	// RVA: 0x8D79DD0 Offset: 0x8D79DD0 VA: 0x8D79DD0
	private bool LoadRawTextureDataImplArrayWithOffset(byte[] data, int offset, int length) { }

	[FreeFunction(Name = "Texture2DScripting::ForceReset", HasExplicitThis = true)]
	// RVA: 0x8D79E50 Offset: 0x8D79E50 VA: 0x8D79E50
	private bool ForceResetImpl(byte[] data, int offset, int length, int width, int height, GraphicsFormat format, TextureColorSpace colorSpace, bool hasMipMap) { }

	[FreeFunction("Texture2DScripting::SetAllPixels32", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D79EF4 Offset: 0x8D79EF4 VA: 0x8D79EF4
	private void SetAllPixels32(Color32[] colors, int miplevel) { }

	[FreeFunction("Texture2DScripting::GetRawTextureData", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D79F60 Offset: 0x8D79F60 VA: 0x8D79F60
	public byte[] GetRawTextureData() { }

	[FreeFunction("Texture2DScripting::GetPixels", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D79FB0 Offset: 0x8D79FB0 VA: 0x8D79FB0
	public Color[] GetPixels(int x, int y, int blockWidth, int blockHeight, int miplevel) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7A04C Offset: 0x8D7A04C VA: 0x8D7A04C
	public Color[] GetPixels(int x, int y, int blockWidth, int blockHeight) { }

	[FreeFunction("Texture2DScripting::GetPixels32", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D7A0DC Offset: 0x8D7A0DC VA: 0x8D7A0DC
	public Color32[] GetPixels32(int miplevel) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7A140 Offset: 0x8D7A140 VA: 0x8D7A140
	public Color32[] GetPixels32() { }

	// RVA: 0x8D7A198 Offset: 0x8D7A198 VA: 0x8D7A198
	internal bool ValidateFormat(TextureFormat format, int width, int height) { }

	// RVA: 0x8D7A2EC Offset: 0x8D7A2EC VA: 0x8D7A2EC
	internal void .ctor(int width, int height, TextureFormat textureFormat, int mipCount, bool linear, IntPtr nativeTex, bool createUninitialized, bool ignoreMipmapLimit, string mipmapLimitGroupName) { }

	// RVA: 0x8D7A50C Offset: 0x8D7A50C VA: 0x8D7A50C
	public void .ctor(int width, int height, TextureFormat textureFormat, bool mipChain, bool linear) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7A604 Offset: 0x8D7A604 VA: 0x8D7A604
	public void .ctor(int width, int height, TextureFormat textureFormat, bool mipChain) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7A6E8 Offset: 0x8D7A6E8 VA: 0x8D7A6E8
	public void .ctor(int width, int height) { }

	// RVA: 0x8D7A790 Offset: 0x8D7A790 VA: 0x8D7A790
	public static Texture2D CreateExternalTexture(int width, int height, TextureFormat format, bool mipChain, bool linear, IntPtr nativeTex) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7A8A8 Offset: 0x8D7A8A8 VA: 0x8D7A8A8
	public void SetPixel(int x, int y, Color color) { }

	// RVA: 0x8D7A980 Offset: 0x8D7A980 VA: 0x8D7A980
	public void SetPixels(int x, int y, int blockWidth, int blockHeight, Color[] colors, int miplevel) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7AA4C Offset: 0x8D7AA4C VA: 0x8D7AA4C
	public void SetPixels(int x, int y, int blockWidth, int blockHeight, Color[] colors) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7AB14 Offset: 0x8D7AB14 VA: 0x8D7AB14
	public void SetPixels(Color[] colors) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7ABFC Offset: 0x8D7ABFC VA: 0x8D7ABFC
	public Color GetPixel(int x, int y) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7ACB8 Offset: 0x8D7ACB8 VA: 0x8D7ACB8
	public Color GetPixelBilinear(float u, float v) { }

	// RVA: 0x8D7AD74 Offset: 0x8D7AD74 VA: 0x8D7AD74
	public void LoadRawTextureData(IntPtr data, int size) { }

	// RVA: 0x8D7AEE4 Offset: 0x8D7AEE4 VA: 0x8D7AEE4
	public void LoadRawTextureData(byte[] data) { }

	// RVA: -1 Offset: -1
	public void LoadRawTextureData<T>(NativeArray<T> data) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79BAF70 Offset: 0x79BAF70 VA: 0x79BAF70
	|-Texture2D.LoadRawTextureData<byte>
	|
	|-RVA: 0x79BB0CC Offset: 0x79BB0CC VA: 0x79BB0CC
	|-Texture2D.LoadRawTextureData<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: 0x8D7B038 Offset: 0x8D7B038 VA: 0x8D7B038
	public void LoadRawTextureDataWithOffset(byte[] data, int offset, int length) { }

	// RVA: 0x8D7B1A8 Offset: 0x8D7B1A8 VA: 0x8D7B1A8
	public bool ForceReset(byte[] data, int offset, int length, int width, int height, TextureFormat textureFormat, bool hasMipMap, bool linear = false) { }

	// RVA: 0x8D7B308 Offset: 0x8D7B308 VA: 0x8D7B308
	public void Apply(bool updateMipmaps, bool makeNoLongerReadable) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7B3A0 Offset: 0x8D7B3A0 VA: 0x8D7B3A0
	public void Apply(bool updateMipmaps) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7B434 Offset: 0x8D7B434 VA: 0x8D7B434
	public void Apply() { }

	// RVA: 0x8D7B4D4 Offset: 0x8D7B4D4 VA: 0x8D7B4D4
	public void ReadPixels(Rect source, int destX, int destY, bool recalculateMipMaps) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7B5B4 Offset: 0x8D7B5B4 VA: 0x8D7B5B4
	public void ReadPixels(Rect source, int destX, int destY) { }

	// RVA: 0x8D7B688 Offset: 0x8D7B688 VA: 0x8D7B688
	public void SetPixels32(Color32[] colors, int miplevel) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7B6F4 Offset: 0x8D7B6F4 VA: 0x8D7B6F4
	public void SetPixels32(Color32[] colors) { }

	// RVA: 0x8D7B760 Offset: 0x8D7B760 VA: 0x8D7B760
	public Color[] GetPixels(int miplevel) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7B810 Offset: 0x8D7B810 VA: 0x8D7B810
	public Color[] GetPixels() { }

	// RVA: 0x8D79864 Offset: 0x8D79864 VA: 0x8D79864
	private void SetPixelImpl_Injected(int image, int mip, int x, int y, ref Color color) { }

	// RVA: 0x8D79990 Offset: 0x8D79990 VA: 0x8D79990
	private void GetPixelImpl_Injected(int image, int mip, int x, int y, out Color ret) { }

	// RVA: 0x8D79ABC Offset: 0x8D79ABC VA: 0x8D79ABC
	private void GetPixelBilinearImpl_Injected(int image, int mip, float u, float v, out Color ret) { }

	// RVA: 0x8D79BDC Offset: 0x8D79BDC VA: 0x8D79BDC
	private void ReadPixelsImpl_Injected(ref Rect source, int destX, int destY, bool recalculateMipMaps) { }
}
