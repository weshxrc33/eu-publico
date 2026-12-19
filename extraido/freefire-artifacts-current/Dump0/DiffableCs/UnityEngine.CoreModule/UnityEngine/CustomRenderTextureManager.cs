// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Graphics/CustomRenderTextureManager.h")]
public static class CustomRenderTextureManager // TypeDefIndex: 42259
{

	// Fields
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static Action<CustomRenderTexture> textureLoaded; // 0x0
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static Action<CustomRenderTexture> textureUnloaded; // 0x8

	// Methods

	[RequiredByNativeCode]
	// RVA: 0x8D506CC Offset: 0x8D506CC VA: 0x8D506CC
	private static void InvokeOnTextureLoaded_Internal(CustomRenderTexture source) { }

	[RequiredByNativeCode]
	// RVA: 0x8D50748 Offset: 0x8D50748 VA: 0x8D50748
	private static void InvokeOnTextureUnloaded_Internal(CustomRenderTexture source) { }
}
