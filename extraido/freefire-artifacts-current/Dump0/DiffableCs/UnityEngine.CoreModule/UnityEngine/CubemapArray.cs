// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Graphics/CubemapArrayTexture.h")]
[ExcludeFromPreset]
public sealed class CubemapArray : Texture // TypeDefIndex: 42348
{

	// Properties
	public override bool isReadable { get; }

	// Methods

	// RVA: 0x8D7F074 Offset: 0x8D7F074 VA: 0x8D7F074 Slot: 10
	public override bool get_isReadable() { }

	[FreeFunction("CubemapArrayScripting::Create")]
	// RVA: 0x8D7F0C4 Offset: 0x8D7F0C4 VA: 0x8D7F0C4
	private static bool Internal_CreateImpl(CubemapArray mono, int ext, int count, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags) { }

	// RVA: 0x8D7F168 Offset: 0x8D7F168 VA: 0x8D7F168
	private static void Internal_Create(CubemapArray mono, int ext, int count, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7F244 Offset: 0x8D7F244 VA: 0x8D7F244
	public void .ctor(int width, int cubemapCount, DefaultFormat format, TextureCreationFlags flags) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7F388 Offset: 0x8D7F388 VA: 0x8D7F388
	public void .ctor(int width, int cubemapCount, DefaultFormat format, TextureCreationFlags flags, int mipCount) { }

	[RequiredByNativeCode]
	// RVA: 0x8D7F2EC Offset: 0x8D7F2EC VA: 0x8D7F2EC
	public void .ctor(int width, int cubemapCount, GraphicsFormat format, TextureCreationFlags flags) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7F3E8 Offset: 0x8D7F3E8 VA: 0x8D7F3E8
	public void .ctor(int width, int cubemapCount, GraphicsFormat format, TextureCreationFlags flags, int mipCount) { }

	// RVA: 0x8D7F650 Offset: 0x8D7F650 VA: 0x8D7F650
	public void .ctor(int width, int cubemapCount, TextureFormat textureFormat, int mipCount, bool linear, bool createUninitialized) { }

	// RVA: 0x8D7F874 Offset: 0x8D7F874 VA: 0x8D7F874
	public void .ctor(int width, int cubemapCount, TextureFormat textureFormat, int mipCount, bool linear) { }

	// RVA: 0x8D7F87C Offset: 0x8D7F87C VA: 0x8D7F87C
	public void .ctor(int width, int cubemapCount, TextureFormat textureFormat, bool mipChain, bool linear, bool createUninitialized) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7F97C Offset: 0x8D7F97C VA: 0x8D7F97C
	public void .ctor(int width, int cubemapCount, TextureFormat textureFormat, bool mipChain, bool linear) { }

	// RVA: 0x8D7FA5C Offset: 0x8D7FA5C VA: 0x8D7FA5C
	public void .ctor(int width, int cubemapCount, TextureFormat textureFormat, bool mipChain) { }

	// RVA: 0x8D7F5F4 Offset: 0x8D7F5F4 VA: 0x8D7F5F4
	private static void ValidateIsNotCrunched(TextureCreationFlags flags) { }
}
