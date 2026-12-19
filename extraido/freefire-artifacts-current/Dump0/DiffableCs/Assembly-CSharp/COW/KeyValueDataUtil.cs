// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class KeyValueDataUtil // TypeDefIndex: 11610
{

	// Fields
	private static readonly object FieldCacheLock; // 0x0
	private static Dictionary<Type, Dictionary<string, FieldInfo>> FieldCache; // 0x8

	// Methods

	// RVA: 0x4CA7A7C Offset: 0x4CA7A7C VA: 0x4CA7A7C
	private static FieldInfo GetCachedField(Type targetType, string fieldName) { }

	// RVA: 0x4CA7E5C Offset: 0x4CA7E5C VA: 0x4CA7E5C
	private static FieldInfo GetKeyValueField(Type targetType, string fieldName) { }

	// RVA: 0x4CA7F7C Offset: 0x4CA7F7C VA: 0x4CA7F7C
	public static void ClearFieldCache() { }

	// RVA: -1 Offset: -1
	public static bool ReadKeyValue<T>(IEnumerable<CSVBaseData> csvDataList, object targetObj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7962D88 Offset: 0x7962D88 VA: 0x7962D88
	|-KeyValueDataUtil.ReadKeyValue<object>
	|
	|-RVA: 0x79632EC Offset: 0x79632EC VA: 0x79632EC
	|-KeyValueDataUtil.ReadKeyValue<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static bool ReadKeyValueOnRegion<T>(IEnumerable<CSVBaseData> csvDataList, string region, string platform, string unityVersion, object targetObj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7963850 Offset: 0x7963850 VA: 0x7963850
	|-KeyValueDataUtil.ReadKeyValueOnRegion<object>
	|
	|-RVA: 0x7963F40 Offset: 0x7963F40 VA: 0x7963F40
	|-KeyValueDataUtil.ReadKeyValueOnRegion<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x4CA811C Offset: 0x4CA811C VA: 0x4CA811C
	private static void .cctor() { }
}
