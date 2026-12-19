// Dll : UnityEngine.ImageConversionModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/ImageConversion/ScriptBindings/ImageConversion.bindings.h")]
[Extension]
public static class ImageConversion // TypeDefIndex: 44551
{

	// Methods

	[Extension]
	[NativeMethod(Name = "ImageConversionBindings::EncodeToPNG", IsFreeFunction = true, ThrowsException = true)]
	// RVA: 0x8DD5FE0 Offset: 0x8DD5FE0 VA: 0x8DD5FE0
	public static byte[] EncodeToPNG(Texture2D tex) { }

	[NativeMethod(Name = "ImageConversionBindings::EncodeToJPG", IsFreeFunction = true, ThrowsException = true)]
	[Extension]
	// RVA: 0x8DD6030 Offset: 0x8DD6030 VA: 0x8DD6030
	public static byte[] EncodeToJPG(Texture2D tex, int quality) { }

	[Extension]
	// RVA: 0x8DD6094 Offset: 0x8DD6094 VA: 0x8DD6094
	public static byte[] EncodeToJPG(Texture2D tex) { }

	[NativeMethod(Name = "ImageConversionBindings::LoadImage", IsFreeFunction = true)]
	[Extension]
	// RVA: 0x8DD60EC Offset: 0x8DD60EC VA: 0x8DD60EC
	public static bool LoadImage(Texture2D tex, byte[] data, bool markNonReadable) { }

	[Extension]
	// RVA: 0x8DD6158 Offset: 0x8DD6158 VA: 0x8DD6158
	public static bool LoadImage(Texture2D tex, byte[] data) { }

	[NativeMethod(Name = "ImageConversionBindings::LoadImagePTR", IsFreeFunction = true)]
	[Extension]
	// RVA: 0x8DD61C4 Offset: 0x8DD61C4 VA: 0x8DD61C4
	public static bool LoadImagePTR(Texture2D tex, IntPtr data, int data_size, bool markNonReadable) { }
}
