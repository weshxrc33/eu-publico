// Dll : UnityEngine.JSONSerializeModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/JSONSerialize/Public/JsonUtility.bindings.h")]
public static class JsonUtility // TypeDefIndex: 44536
{

	// Methods

	[FreeFunction("ToJsonInternal", true)]
	[ThreadSafe]
	// RVA: 0x8DEBD48 Offset: 0x8DEBD48 VA: 0x8DEBD48
	private static string ToJsonInternal(object obj, bool prettyPrint) { }

	[ThreadSafe]
	[FreeFunction("FromJsonInternal", true, ThrowsException = true)]
	// RVA: 0x8DEBDAC Offset: 0x8DEBDAC VA: 0x8DEBDAC
	private static object FromJsonInternal(string json, object objectToOverwrite, Type type) { }

	// RVA: 0x8DEBE18 Offset: 0x8DEBE18 VA: 0x8DEBE18
	public static string ToJson(object obj) { }

	// RVA: 0x8DEBE20 Offset: 0x8DEBE20 VA: 0x8DEBE20
	public static string ToJson(object obj, bool prettyPrint) { }

	// RVA: -1 Offset: -1
	public static T FromJson<T>(string json) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7962678 Offset: 0x7962678 VA: 0x7962678
	|-JsonUtility.FromJson<CustomWeaponParams>
	|
	|-RVA: 0x79627C8 Offset: 0x79627C8 VA: 0x79627C8
	|-JsonUtility.FromJson<object>
	|
	|-RVA: 0x79628F0 Offset: 0x79628F0 VA: 0x79628F0
	|-JsonUtility.FromJson<__Il2CppFullySharedGenericType>
	|
	|-RVA: 0x7962A74 Offset: 0x7962A74 VA: 0x7962A74
	|-JsonUtility.FromJson<UnityWebViewInstanceHandler.ConsoleMessage_iOS>
	*/

	// RVA: 0x8DEBFB8 Offset: 0x8DEBFB8 VA: 0x8DEBFB8
	public static object FromJson(string json, Type type) { }
}
