// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Graphics/Texture3D.h")]
[ExcludeFromPreset]
public sealed class Texture3D : Texture // TypeDefIndex: 42346
{

	// Properties
	public override bool isReadable { get; }

	// Methods

	// RVA: 0x8D7D564 Offset: 0x8D7D564 VA: 0x8D7D564 Slot: 10
	public override bool get_isReadable() { }

	[FreeFunction("Texture3DScripting::Create")]
	// RVA: 0x8D7D5B4 Offset: 0x8D7D5B4 VA: 0x8D7D5B4
	private static bool Internal_CreateImpl(Texture3D mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, IntPtr nativeTex) { }

	// RVA: 0x8D7D658 Offset: 0x8D7D658 VA: 0x8D7D658
	private static void Internal_Create(Texture3D mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, IntPtr nativeTex) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7D754 Offset: 0x8D7D754 VA: 0x8D7D754
	public void .ctor(int width, int height, int depth, DefaultFormat format, TextureCreationFlags flags) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7D8A8 Offset: 0x8D7D8A8 VA: 0x8D7D8A8
	public void .ctor(int width, int height, int depth, DefaultFormat format, TextureCreationFlags flags, int mipCount) { }

	[ExcludeFromDocs]
	[RequiredByNativeCode]
	// RVA: 0x8D7D804 Offset: 0x8D7D804 VA: 0x8D7D804
	public void .ctor(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7D910 Offset: 0x8D7D910 VA: 0x8D7D910
	public void .ctor(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags, int mipCount) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7DB74 Offset: 0x8D7DB74 VA: 0x8D7DB74
	public void .ctor(int width, int height, int depth, TextureFormat textureFormat, int mipCount) { }

	// RVA: 0x8D7DB98 Offset: 0x8D7DB98 VA: 0x8D7DB98
	public void .ctor(int width, int height, int depth, TextureFormat textureFormat, int mipCount, IntPtr nativeTex) { }

	// RVA: 0x8D7DBB8 Offset: 0x8D7DBB8 VA: 0x8D7DBB8
	public void .ctor(int width, int height, int depth, TextureFormat textureFormat, int mipCount, IntPtr nativeTex, bool createUninitialized) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7DDEC Offset: 0x8D7DDEC VA: 0x8D7DDEC
	public void .ctor(int width, int height, int depth, TextureFormat textureFormat, bool mipChain) { }

	// RVA: 0x8D7DEDC Offset: 0x8D7DEDC VA: 0x8D7DEDC
	public void .ctor(int width, int height, int depth, TextureFormat textureFormat, bool mipChain, bool createUninitialized) { }

	// RVA: 0x8D7DFD0 Offset: 0x8D7DFD0 VA: 0x8D7DFD0
	public void .ctor(int width, int height, int depth, TextureFormat textureFormat, bool mipChain, IntPtr nativeTex) { }

	// RVA: 0x8D7DB18 Offset: 0x8D7DB18 VA: 0x8D7DB18
	private static void ValidateIsNotCrunched(TextureCreationFlags flags) { }
}
