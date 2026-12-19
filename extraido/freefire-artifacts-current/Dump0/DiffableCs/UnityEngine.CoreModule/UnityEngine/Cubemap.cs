// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Graphics/CubemapTexture.h")]
[ExcludeFromPreset]
public sealed class Cubemap : Texture // TypeDefIndex: 42345
{

	// Properties
	public TextureFormat format { get; }
	public override bool isReadable { get; }
	internal bool isPreProcessed { get; }
	public bool streamingMipmaps { get; }
	public int streamingMipmapsPriority { get; }
	public int requestedMipmapLevel { get; set; }
	internal bool loadAllMips { get; set; }
	public int desiredMipmapLevel { get; }
	public int loadingMipmapLevel { get; }
	public int loadedMipmapLevel { get; }

	// Methods

	[NativeName("GetTextureFormat")]
	// RVA: 0x8D7B8AC Offset: 0x8D7B8AC VA: 0x8D7B8AC
	public TextureFormat get_format() { }

	[FreeFunction("CubemapScripting::Create")]
	// RVA: 0x8D7B8FC Offset: 0x8D7B8FC VA: 0x8D7B8FC
	private static bool Internal_CreateImpl(Cubemap mono, int ext, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, IntPtr nativeTex) { }

	// RVA: 0x8D7B9A0 Offset: 0x8D7B9A0 VA: 0x8D7B9A0
	private static void Internal_Create(Cubemap mono, int ext, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, IntPtr nativeTex) { }

	[FreeFunction(Name = "CubemapScripting::Apply", HasExplicitThis = true)]
	// RVA: 0x8D7BA7C Offset: 0x8D7BA7C VA: 0x8D7BA7C
	private void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable) { }

	[FreeFunction("CubemapScripting::UpdateExternalTexture", HasExplicitThis = true)]
	// RVA: 0x8D7BAE8 Offset: 0x8D7BAE8 VA: 0x8D7BAE8
	public void UpdateExternalTexture(IntPtr nativeTexture) { }

	// RVA: 0x8D7BB4C Offset: 0x8D7BB4C VA: 0x8D7BB4C Slot: 10
	public override bool get_isReadable() { }

	[NativeName("SetPixel")]
	// RVA: 0x8D7BB9C Offset: 0x8D7BB9C VA: 0x8D7BB9C
	private void SetPixelImpl(int image, int mip, int x, int y, Color color) { }

	[NativeName("GetPixel")]
	// RVA: 0x8D7BCC4 Offset: 0x8D7BCC4 VA: 0x8D7BCC4
	private Color GetPixelImpl(int image, int mip, int x, int y) { }

	[NativeName("FixupEdges")]
	// RVA: 0x8D7BDF0 Offset: 0x8D7BDF0 VA: 0x8D7BDF0
	public void SmoothEdges(int smoothRegionWidthInPixels) { }

	// RVA: 0x8D7BE54 Offset: 0x8D7BE54 VA: 0x8D7BE54
	public void SmoothEdges() { }

	[FreeFunction(Name = "CubemapScripting::GetPixels", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D7BEAC Offset: 0x8D7BEAC VA: 0x8D7BEAC
	public Color[] GetPixels(CubemapFace face, int miplevel) { }

	// RVA: 0x8D7BF18 Offset: 0x8D7BF18 VA: 0x8D7BF18
	public Color[] GetPixels(CubemapFace face) { }

	[FreeFunction(Name = "CubemapScripting::SetPixels", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D7BF84 Offset: 0x8D7BF84 VA: 0x8D7BF84
	public void SetPixels(Color[] colors, CubemapFace face, int miplevel) { }

	[FreeFunction(Name = "CubemapScripting::SetPixelDataArray", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D7C004 Offset: 0x8D7C004 VA: 0x8D7C004
	private bool SetPixelDataImplArray(Array data, int mipLevel, int face, int elementSize, int dataArraySize, int sourceDataStartIndex = 0) { }

	[FreeFunction(Name = "CubemapScripting::SetPixelData", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D7C0A8 Offset: 0x8D7C0A8 VA: 0x8D7C0A8
	private bool SetPixelDataImpl(IntPtr data, int mipLevel, int face, int elementSize, int dataArraySize, int sourceDataStartIndex = 0) { }

	// RVA: 0x8D7C14C Offset: 0x8D7C14C VA: 0x8D7C14C
	public void SetPixels(Color[] colors, CubemapFace face) { }

	// RVA: 0x8D7C1C0 Offset: 0x8D7C1C0 VA: 0x8D7C1C0
	private IntPtr GetWritableImageData(int frame) { }

	// RVA: 0x8D7C224 Offset: 0x8D7C224 VA: 0x8D7C224
	internal bool get_isPreProcessed() { }

	// RVA: 0x8D7C274 Offset: 0x8D7C274 VA: 0x8D7C274
	public bool get_streamingMipmaps() { }

	// RVA: 0x8D7C2C4 Offset: 0x8D7C2C4 VA: 0x8D7C2C4
	public int get_streamingMipmapsPriority() { }

	[FreeFunction(Name = "GetTextureStreamingManager().GetRequestedMipmapLevel", HasExplicitThis = true)]
	// RVA: 0x8D7C314 Offset: 0x8D7C314 VA: 0x8D7C314
	public int get_requestedMipmapLevel() { }

	[FreeFunction(Name = "GetTextureStreamingManager().SetRequestedMipmapLevel", HasExplicitThis = true)]
	// RVA: 0x8D7C364 Offset: 0x8D7C364 VA: 0x8D7C364
	public void set_requestedMipmapLevel(int value) { }

	[FreeFunction(Name = "GetTextureStreamingManager().GetLoadAllMips", HasExplicitThis = true)]
	// RVA: 0x8D7C3C8 Offset: 0x8D7C3C8 VA: 0x8D7C3C8
	internal bool get_loadAllMips() { }

	[FreeFunction(Name = "GetTextureStreamingManager().SetLoadAllMips", HasExplicitThis = true)]
	// RVA: 0x8D7C418 Offset: 0x8D7C418 VA: 0x8D7C418
	internal void set_loadAllMips(bool value) { }

	[FreeFunction(Name = "GetTextureStreamingManager().GetDesiredMipmapLevel", HasExplicitThis = true)]
	// RVA: 0x8D7C47C Offset: 0x8D7C47C VA: 0x8D7C47C
	public int get_desiredMipmapLevel() { }

	[FreeFunction(Name = "GetTextureStreamingManager().GetLoadingMipmapLevel", HasExplicitThis = true)]
	// RVA: 0x8D7C4CC Offset: 0x8D7C4CC VA: 0x8D7C4CC
	public int get_loadingMipmapLevel() { }

	[FreeFunction(Name = "GetTextureStreamingManager().GetLoadedMipmapLevel", HasExplicitThis = true)]
	// RVA: 0x8D7C51C Offset: 0x8D7C51C VA: 0x8D7C51C
	public int get_loadedMipmapLevel() { }

	[FreeFunction(Name = "GetTextureStreamingManager().ClearRequestedMipmapLevel", HasExplicitThis = true)]
	// RVA: 0x8D7C56C Offset: 0x8D7C56C VA: 0x8D7C56C
	public void ClearRequestedMipmapLevel() { }

	[FreeFunction(Name = "GetTextureStreamingManager().IsRequestedMipmapLevelLoaded", HasExplicitThis = true)]
	// RVA: 0x8D7C5BC Offset: 0x8D7C5BC VA: 0x8D7C5BC
	public bool IsRequestedMipmapLevelLoaded() { }

	// RVA: 0x8D7C60C Offset: 0x8D7C60C VA: 0x8D7C60C
	internal bool ValidateFormat(TextureFormat format, int width) { }

	// RVA: 0x8D7C704 Offset: 0x8D7C704 VA: 0x8D7C704
	internal bool ValidateFormat(GraphicsFormat format, int width) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7C85C Offset: 0x8D7C85C VA: 0x8D7C85C
	public void .ctor(int width, DefaultFormat format, TextureCreationFlags flags) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7C980 Offset: 0x8D7C980 VA: 0x8D7C980
	public void .ctor(int width, DefaultFormat format, TextureCreationFlags flags, int mipCount) { }

	[ExcludeFromDocs]
	[RequiredByNativeCode]
	// RVA: 0x8D7C8F4 Offset: 0x8D7C8F4 VA: 0x8D7C8F4
	public void .ctor(int width, GraphicsFormat format, TextureCreationFlags flags) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7C9D0 Offset: 0x8D7C9D0 VA: 0x8D7C9D0
	public void .ctor(int width, GraphicsFormat format, TextureCreationFlags flags, int mipCount) { }

	// RVA: 0x8D7CC28 Offset: 0x8D7CC28 VA: 0x8D7CC28
	internal void .ctor(int width, TextureFormat textureFormat, int mipCount, IntPtr nativeTex, bool createUninitialized) { }

	// RVA: 0x8D7CE44 Offset: 0x8D7CE44 VA: 0x8D7CE44
	public void .ctor(int width, TextureFormat textureFormat, bool mipChain) { }

	// RVA: 0x8D7CF00 Offset: 0x8D7CF00 VA: 0x8D7CF00
	public void .ctor(int width, TextureFormat textureFormat, bool mipChain, bool createUninitialized) { }

	// RVA: 0x8D7CFC0 Offset: 0x8D7CFC0 VA: 0x8D7CFC0
	public void .ctor(int width, TextureFormat format, int mipCount) { }

	// RVA: 0x8D7CFCC Offset: 0x8D7CFCC VA: 0x8D7CFCC
	public void .ctor(int width, TextureFormat format, int mipCount, bool createUninitialized) { }

	// RVA: 0x8D7CFD8 Offset: 0x8D7CFD8 VA: 0x8D7CFD8
	public static Cubemap CreateExternalTexture(int width, TextureFormat format, bool mipmap, IntPtr nativeTex) { }

	// RVA: -1 Offset: -1
	public void SetPixelData<T>(T[] data, int mipLevel, CubemapFace face, int sourceDataStartIndex = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F5AE4 Offset: 0x78F5AE4 VA: 0x78F5AE4
	|-Cubemap.SetPixelData<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void SetPixelData<T>(NativeArray<T> data, int mipLevel, CubemapFace face, int sourceDataStartIndex = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F5834 Offset: 0x78F5834 VA: 0x78F5834
	|-Cubemap.SetPixelData<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: -1 Offset: -1
	public NativeArray<T> GetPixelData<T>(int mipLevel, CubemapFace face) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F547C Offset: 0x78F547C VA: 0x78F547C
	|-Cubemap.GetPixelData<__Il2CppFullySharedGenericStructType>
	*/

	[ExcludeFromDocs]
	// RVA: 0x8D7D0F8 Offset: 0x8D7D0F8 VA: 0x8D7D0F8
	public void SetPixel(CubemapFace face, int x, int y, Color color) { }

	// RVA: 0x8D7D1DC Offset: 0x8D7D1DC VA: 0x8D7D1DC
	public void SetPixel(CubemapFace face, int x, int y, Color color, int mip) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7D2C4 Offset: 0x8D7D2C4 VA: 0x8D7D2C4
	public Color GetPixel(CubemapFace face, int x, int y) { }

	// RVA: 0x8D7D2CC Offset: 0x8D7D2CC VA: 0x8D7D2CC
	public Color GetPixel(CubemapFace face, int x, int y, int mip) { }

	// RVA: 0x8D7D398 Offset: 0x8D7D398 VA: 0x8D7D398
	public void Apply(bool updateMipmaps, bool makeNoLongerReadable) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7D430 Offset: 0x8D7D430 VA: 0x8D7D430
	public void Apply(bool updateMipmaps) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7D4C4 Offset: 0x8D7D4C4 VA: 0x8D7D4C4
	public void Apply() { }

	// RVA: 0x8D7CBCC Offset: 0x8D7CBCC VA: 0x8D7CBCC
	private static void ValidateIsNotCrunched(TextureCreationFlags flags) { }

	// RVA: 0x8D7BC28 Offset: 0x8D7BC28 VA: 0x8D7BC28
	private void SetPixelImpl_Injected(int image, int mip, int x, int y, ref Color color) { }

	// RVA: 0x8D7BD54 Offset: 0x8D7BD54 VA: 0x8D7BD54
	private void GetPixelImpl_Injected(int image, int mip, int x, int y, out Color ret) { }
}
