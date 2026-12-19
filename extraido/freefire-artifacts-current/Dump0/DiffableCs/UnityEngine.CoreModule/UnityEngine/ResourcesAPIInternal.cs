// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Export/Resources/Resources.bindings.h")]
[NativeHeader("Runtime/Misc/ResourceManagerUtility.h")]
internal static class ResourcesAPIInternal // TypeDefIndex: 42402
{

	// Methods

	[TypeInferenceRule]
	[FreeFunction(, , RelatedShaderName2 = , , )]
	// RVA: 0x8D97548 Offset: 0x8D97548 VA: 0x8D97548
	public static Object[] FindObjectsOfTypeAll(Type type) { }

	[FreeFunction("GetShaderNameRegistry().FindShader")]
	// RVA: 0x8D97598 Offset: 0x8D97598 VA: 0x8D97598
	public static Shader FindShaderByName(string name) { }

	[NativeThrows]
	[TypeInferenceRule]
	[FreeFunction(, , )]
	// RVA: 0x8D975E8 Offset: 0x8D975E8 VA: 0x8D975E8
	public static Object Load(string path, Type systemTypeInstance) { }

	[FreeFunction("Resources_Bindings::LoadAsyncInternal")]
	// RVA: 0x8D9764C Offset: 0x8D9764C VA: 0x8D9764C
	internal static ResourceRequest LoadAsyncInternal(string path, Type type) { }

	[FreeFunction("Scripting::UnloadAssetFromScripting")]
	// RVA: 0x8D976B0 Offset: 0x8D976B0 VA: 0x8D976B0
	public static void UnloadAsset(Object assetToUnload) { }
}
