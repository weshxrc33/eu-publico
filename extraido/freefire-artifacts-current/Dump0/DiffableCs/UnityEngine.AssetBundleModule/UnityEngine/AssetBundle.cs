// Dll : UnityEngine.AssetBundleModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Scripting/ScriptingExportUtility.h")]
[NativeHeader("Modules/AssetBundle/Public/AssetBundleLoadFromMemoryAsyncOperation.h")]
[NativeHeader("Modules/AssetBundle/Public/AssetBundleLoadFromManagedStreamAsyncOperation.h")]
[ExcludeFromPreset]
[NativeHeader("Runtime/Scripting/ScriptingObjectWithIntPtrField.h")]
[NativeHeader("Runtime/Scripting/ScriptingUtility.h")]
[NativeHeader("Modules/AssetBundle/Public/AssetBundleLoadAssetOperation.h")]
[NativeHeader("Modules/AssetBundle/Public/AssetBundleLoadFromFileAsyncOperation.h")]
[NativeHeader("Modules/AssetBundle/Public/AssetBundleLoadAssetUtility.h")]
[NativeHeader("Modules/AssetBundle/Public/AssetBundleUtility.h")]
[NativeHeader("Modules/AssetBundle/Public/AssetBundleSaveAndLoadHelper.h")]
[NativeHeader("AssetBundleScriptingClasses.h")]
public class AssetBundle : Object // TypeDefIndex: 44522
{

	// Properties
	public bool isStreamedSceneAssetBundle { get; }

	// Methods

	// RVA: 0x8D32CAC Offset: 0x8D32CAC VA: 0x8D32CAC
	private void .ctor() { }

	[FreeFunction("GetAllAssetBundles")]
	// RVA: 0x8D32D34 Offset: 0x8D32D34 VA: 0x8D32D34
	internal static AssetBundle[] GetAllLoadedAssetBundles_Native() { }

	// RVA: 0x8D32D74 Offset: 0x8D32D74 VA: 0x8D32D74
	public static IEnumerable<AssetBundle> GetAllLoadedAssetBundles() { }

	[FreeFunction("LoadFromFileAsync")]
	// RVA: 0x8D32DB4 Offset: 0x8D32DB4 VA: 0x8D32DB4
	internal static AssetBundleCreateRequest LoadFromFileAsync_Internal(string path, uint crc, ulong offset) { }

	// RVA: 0x8D32E20 Offset: 0x8D32E20 VA: 0x8D32E20
	public static AssetBundleCreateRequest LoadFromFileAsync(string path) { }

	[FreeFunction("LoadFromFile")]
	// RVA: 0x8D32E80 Offset: 0x8D32E80 VA: 0x8D32E80
	internal static AssetBundle LoadFromFile_Internal(string path, uint crc, ulong offset) { }

	// RVA: 0x8D32EEC Offset: 0x8D32EEC VA: 0x8D32EEC
	public static AssetBundle LoadFromFile(string path) { }

	[NativeMethod("GetIsStreamedSceneAssetBundle")]
	// RVA: 0x8D32F4C Offset: 0x8D32F4C VA: 0x8D32F4C
	public bool get_isStreamedSceneAssetBundle() { }

	// RVA: 0x8D32F9C Offset: 0x8D32F9C VA: 0x8D32F9C
	public Object LoadAsset(string name) { }

	// RVA: -1 Offset: -1
	public T LoadAsset<T>(string name) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78CE9E4 Offset: 0x78CE9E4 VA: 0x78CE9E4
	|-AssetBundle.LoadAsset<object>
	*/

	[TypeInferenceRule]
	// RVA: 0x8D33034 Offset: 0x8D33034 VA: 0x8D33034
	public Object LoadAsset(string name, Type type) { }

	[TypeInferenceRule]
	[NativeMethod(Field = , swigCPtr = , BrightnessID = )]
	[NativeThrows(cloudEffectParent = , m_SidewaysDir = , m_ForwardDir = , mDeIceWallInside = , <ThrowsException>k__BackingField = , )]
	// RVA: 0x8D33194 Offset: 0x8D33194 VA: 0x8D33194
	private Object LoadAsset_Internal(string name, Type type) { }

	// RVA: 0x8D33200 Offset: 0x8D33200 VA: 0x8D33200
	public AssetBundleRequest LoadAssetAsync(string name) { }

	// RVA: -1 Offset: -1
	public AssetBundleRequest LoadAssetAsync<T>(string name) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78CEB14 Offset: 0x78CEB14 VA: 0x78CEB14
	|-AssetBundle.LoadAssetAsync<object>
	|
	|-RVA: 0x78CEBC4 Offset: 0x78CEBC4 VA: 0x78CEBC4
	|-AssetBundle.LoadAssetAsync<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8D33298 Offset: 0x8D33298 VA: 0x8D33298
	public AssetBundleRequest LoadAssetAsync(string name, Type type) { }

	// RVA: -1 Offset: -1
	internal static T[] ConvertObjects<T>(Object[] rawObjects) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78CE780 Offset: 0x78CE780 VA: 0x78CE780
	|-AssetBundle.ConvertObjects<object>
	*/

	// RVA: -1 Offset: -1
	public T[] LoadAllAssets<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78CE914 Offset: 0x78CE914 VA: 0x78CE914
	|-AssetBundle.LoadAllAssets<object>
	*/

	// RVA: 0x8D33464 Offset: 0x8D33464 VA: 0x8D33464
	public Object[] LoadAllAssets(Type type) { }

	[NativeThrows]
	[NativeMethod("LoadAssetAsync_Internal")]
	// RVA: 0x8D333F8 Offset: 0x8D333F8 VA: 0x8D333F8
	private AssetBundleRequest LoadAssetAsync_Internal(string name, Type type) { }

	[NativeMethod("Unload")]
	[NativeThrows]
	// RVA: 0x8D335F0 Offset: 0x8D335F0 VA: 0x8D335F0
	public void Unload(bool unloadAllLoadedObjects) { }

	[NativeMethod("GetAllScenePaths")]
	// RVA: 0x8D33654 Offset: 0x8D33654 VA: 0x8D33654
	public string[] GetAllScenePaths() { }

	[NativeThrows]
	[NativeMethod("LoadAssetWithSubAssets_Internal")]
	// RVA: 0x8D33584 Offset: 0x8D33584 VA: 0x8D33584
	internal Object[] LoadAssetWithSubAssets_Internal(string name, Type type) { }
}
