// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[ExcludeFromPreset]
[NativeHeader("Runtime/Graphics/Texture2DArray.h")]
public sealed class Texture2DArray : Texture // TypeDefIndex: 42347
{

	// Properties
	public static int allSlices { get; }
	public override bool isReadable { get; }

	// Methods

	[NativeName("GetAllTextureLayersIdentifier")]
	// RVA: 0x8D7E0CC Offset: 0x8D7E0CC VA: 0x8D7E0CC
	public static int get_allSlices() { }

	// RVA: 0x8D7E10C Offset: 0x8D7E10C VA: 0x8D7E10C Slot: 10
	public override bool get_isReadable() { }

	[FreeFunction("Texture2DArrayScripting::Create")]
	// RVA: 0x8D7E15C Offset: 0x8D7E15C VA: 0x8D7E15C
	private static bool Internal_CreateImpl(Texture2DArray mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags) { }

	// RVA: 0x8D7E1F8 Offset: 0x8D7E1F8 VA: 0x8D7E1F8
	private static void Internal_Create(Texture2DArray mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags) { }

	// RVA: 0x8D7E2E4 Offset: 0x8D7E2E4 VA: 0x8D7E2E4
	internal bool ValidateFormat(TextureFormat format, int width, int height) { }

	// RVA: 0x8D7E3E8 Offset: 0x8D7E3E8 VA: 0x8D7E3E8
	internal bool ValidateFormat(GraphicsFormat format, int width, int height) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7E568 Offset: 0x8D7E568 VA: 0x8D7E568
	public void .ctor(int width, int height, int depth, DefaultFormat format, TextureCreationFlags flags) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7E6BC Offset: 0x8D7E6BC VA: 0x8D7E6BC
	public void .ctor(int width, int height, int depth, DefaultFormat format, TextureCreationFlags flags, int mipCount) { }

	[RequiredByNativeCode]
	// RVA: 0x8D7E618 Offset: 0x8D7E618 VA: 0x8D7E618
	public void .ctor(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7E914 Offset: 0x8D7E914 VA: 0x8D7E914
	public void .ctor(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags, int mipCount) { }

	// RVA: 0x8D7EB1C Offset: 0x8D7EB1C VA: 0x8D7EB1C
	public void .ctor(int width, int height, int depth, TextureFormat textureFormat, int mipCount, bool linear, bool createUninitialized) { }

	// RVA: 0x8D7ED64 Offset: 0x8D7ED64 VA: 0x8D7ED64
	public void .ctor(int width, int height, int depth, TextureFormat textureFormat, int mipCount, bool linear) { }

	// RVA: 0x8D7ED84 Offset: 0x8D7ED84 VA: 0x8D7ED84
	public void .ctor(int width, int height, int depth, TextureFormat textureFormat, bool mipChain, bool linear, bool createUninitialized) { }

	// RVA: 0x8D7EE88 Offset: 0x8D7EE88 VA: 0x8D7EE88
	public void .ctor(int width, int height, int depth, TextureFormat textureFormat, bool mipChain, bool linear) { }

	[ExcludeFromDocs]
	// RVA: 0x8D7EF84 Offset: 0x8D7EF84 VA: 0x8D7EF84
	public void .ctor(int width, int height, int depth, TextureFormat textureFormat, bool mipChain) { }

	// RVA: 0x8D7E8B8 Offset: 0x8D7E8B8 VA: 0x8D7E8B8
	private static void ValidateIsNotCrunched(TextureCreationFlags flags) { }
}
