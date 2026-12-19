// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Export/Resources/Resources.bindings.h")]
[NativeHeader("Runtime/Misc/ResourceManagerUtility.h")]
public sealed class Resources // TypeDefIndex: 42404
{

	// Methods

	// RVA: -1 Offset: -1
	internal static T[] ConvertObjects<T>(Object[] rawObjects) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79989D4 Offset: 0x79989D4 VA: 0x79989D4
	|-Resources.ConvertObjects<object>
	*/

	// RVA: 0x8D97AC8 Offset: 0x8D97AC8 VA: 0x8D97AC8
	public static Object[] FindObjectsOfTypeAll(Type type) { }

	// RVA: -1 Offset: -1
	public static T[] FindObjectsOfTypeAll<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7998B68 Offset: 0x7998B68 VA: 0x7998B68
	|-Resources.FindObjectsOfTypeAll<object>
	*/

	// RVA: 0x8D97B64 Offset: 0x8D97B64 VA: 0x8D97B64
	public static Object Load(string path) { }

	// RVA: -1 Offset: -1
	public static T Load<T>(string path) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7998C24 Offset: 0x7998C24 VA: 0x7998C24
	|-Resources.Load<object>
	*/

	// RVA: 0x8D97464 Offset: 0x8D97464 VA: 0x8D97464
	public static Object Load(string path, Type systemTypeInstance) { }

	// RVA: -1 Offset: -1
	public static T LoadAudioClipByBytes<T>(byte[] data) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7998D4C Offset: 0x7998D4C VA: 0x7998D4C
	|-Resources.LoadAudioClipByBytes<object>
	*/

	[TypeInferenceRule]
	[FreeFunction(, , )]
	// RVA: 0x8D97C64 Offset: 0x8D97C64 VA: 0x8D97C64
	public static Object LoadAudioClipByBytes(byte[] data, Type systemTypeInstance) { }

	// RVA: 0x8D97CC8 Offset: 0x8D97CC8 VA: 0x8D97CC8
	public static ResourceRequest LoadAsync(string path) { }

	// RVA: 0x8D97DC8 Offset: 0x8D97DC8 VA: 0x8D97DC8
	public static ResourceRequest LoadAsync(string path, Type type) { }

	// RVA: 0x8D97E6C Offset: 0x8D97E6C VA: 0x8D97E6C
	public static void UnloadAsset(Object assetToUnload) { }

	[FreeFunction("Scripting::UnloadPrefabAssetFromScripting")]
	// RVA: 0x8D97F08 Offset: 0x8D97F08 VA: 0x8D97F08
	public static void UnloadPrefabAsset(Object assetToUnload) { }

	[FreeFunction("Scripting::EnableReportOutOfBoundsErrorLogs")]
	// RVA: 0x8D97F58 Offset: 0x8D97F58 VA: 0x8D97F58
	public static void EnableReportOutOfBoundsErrorLogs(bool enable) { }

	[FreeFunction("Scripting::EnableLogOutOfBoundsErrorNonFatal")]
	// RVA: 0x8D97FA8 Offset: 0x8D97FA8 VA: 0x8D97FA8
	public static void EnableLogOutOfBoundsErrorNonFatal(bool enable) { }

	[FreeFunction("Scripting::GetOutOfBoundsErrorLogs")]
	// RVA: 0x8D97FF8 Offset: 0x8D97FF8 VA: 0x8D97FF8
	public static string[] GetOutOfBoundsErrorLogs() { }

	[FreeFunction("Scripting::EnableReportIOFailedLogs")]
	// RVA: 0x8D98038 Offset: 0x8D98038 VA: 0x8D98038
	public static void EnableReportIOFailedLogs(bool enable) { }

	[FreeFunction("Scripting::GetIOFailedLogs")]
	// RVA: 0x8D98088 Offset: 0x8D98088 VA: 0x8D98088
	public static string[] GetIOFailedLogs() { }

	[FreeFunction("Resources_Bindings::UnloadUnusedAssets")]
	// RVA: 0x8D980C8 Offset: 0x8D980C8 VA: 0x8D980C8
	public static AsyncOperation UnloadUnusedAssets() { }

	[FreeFunction("Resources_Bindings::StartPersistentManagerLockWaitTimer")]
	// RVA: 0x8D98108 Offset: 0x8D98108 VA: 0x8D98108
	public static void StartPersistentManagerLockWaitTimer() { }

	[FreeFunction("Resources_Bindings::StopPersistentManagerLockWaitTimer")]
	// RVA: 0x8D98148 Offset: 0x8D98148 VA: 0x8D98148
	public static double StopPersistentManagerLockWaitTimer() { }

	[FreeFunction("Resources_Bindings::SetYieldMutexDuringAsyncLoad")]
	// RVA: 0x8D98188 Offset: 0x8D98188 VA: 0x8D98188
	public static void SetYieldMutexDuringAsyncLoad(bool enable) { }

	[FreeFunction("Resources_Bindings::InstanceIDToObject")]
	// RVA: 0x8D981D8 Offset: 0x8D981D8 VA: 0x8D981D8
	public static Object InstanceIDToObject(int instanceID) { }
}
